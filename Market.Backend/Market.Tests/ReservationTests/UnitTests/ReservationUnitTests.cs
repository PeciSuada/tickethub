using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Sales.Reservations.Commands.Create;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Settings;

namespace Market.Tests.ReservationTests.UnitTests;

/// <summary>
/// Rules of seat reservation, tested with the real <see cref="CreateReservationCommandHandler"/>
/// on an in-memory database (no web server, no SQL Server).
/// </summary>
public class ReservationUnitTests
{
    private const decimal SeatPrice = 50m;

    /// <summary>
    /// Ids of the data created by <see cref="SeedHallAsync"/>.
    /// </summary>
    private sealed record Hall(int EventId, int SeatId);

    private static DatabaseContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // each test gets its own empty database
            .Options;

        return new DatabaseContext(options, TimeProvider.System);
    }

    /// <summary>
    /// One published event in one hall with ONE seat that has a price, plus the settings the handler reads.
    /// </summary>
    private static async Task<Hall> SeedHallAsync(DatabaseContext db)
    {
        var venue = new VenueEntity { Name = "Test hall", Address = "Test street 1", CityId = 1, IsEnabled = true };
        var sector = new SectorEntity { Name = "Floor", Venue = venue, IsEnabled = true };
        var category = new SeatCategoryEntity { Name = "Standard", IsEnabled = true };

        var ev = new EventEntity
        {
            OrganizerId = 1,
            EventCategoryId = 1,
            Venue = venue,
            Title = "Test concert",
            Status = EventStatus.Published,
            StartsAtUtc = DateTime.UtcNow.AddDays(10),
            EndsAtUtc = DateTime.UtcNow.AddDays(10).AddHours(2)
        };

        var seat = new SeatEntity
        {
            Sector = sector,
            SeatCategory = category,
            RowLabel = "A",
            Number = 1,
            IsEnabled = true
        };

        var price = new EventPriceEntity { Event = ev, SeatCategory = category, Price = SeatPrice };

        // the handler reads these from the database (the real ones come from the migration)
        db.AppSettings.AddRange(
            new AppSettingEntity { Key = "Reservation.DurationMinutes", Value = "15" },
            new AppSettingEntity { Key = "Refund.DeadlineDays", Value = "7" },
            new AppSettingEntity { Key = "Reservation.MaxSeats", Value = "6" },
            new AppSettingEntity { Key = "Finance.BaseCurrency", Value = "BAM" });

        db.AddRange(venue, sector, category, ev, seat, price);
        await db.SaveChangesAsync();

        return new Hall(ev.Id, seat.Id);
    }

    [Fact]
    public async Task Reserve_SeatHeldByAnotherBuyer_ThrowsConflict()
    {
        // Arrange: buyer 1 holds the only seat
        using var db = CreateDb();
        var hall = await SeedHallAsync(db);
        var command = new CreateReservationCommand { EventId = hall.EventId, SeatIds = [hall.SeatId] };

        await new CreateReservationCommandHandler(db, new FakeCurrentUser(1)).Handle(command, CancellationToken.None);

        // Act + Assert: buyer 2 wants the same seat -> 409 and nothing is saved for him
        var secondBuyer = new CreateReservationCommandHandler(db, new FakeCurrentUser(2));
        await Assert.ThrowsAsync<MarketConflictException>(() => secondBuyer.Handle(command, CancellationToken.None));

        Assert.Equal(1, await db.Reservations.CountAsync());
        Assert.Equal(1, await db.ReservationSeats.CountAsync(x => x.IsActive));
    }

    [Fact]
    public async Task Reserve_SeatOfExpiredReservation_Succeeds_AndOldReservationIsReleased()
    {
        // Arrange: buyer 1 held the seat, but his time ran out one minute ago (the release job has not run yet)
        using var db = CreateDb();
        var hall = await SeedHallAsync(db);

        db.Reservations.Add(new ReservationEntity
        {
            MarketUserId = 1,
            EventId = hall.EventId,
            Status = ReservationStatus.Active,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-1),
            Seats =
            [
                new ReservationSeatEntity { EventId = hall.EventId, SeatId = hall.SeatId, Price = SeatPrice, IsActive = true }
            ]
        });
        await db.SaveChangesAsync();

        // Act: buyer 2 reserves the same seat
        var handler = new CreateReservationCommandHandler(db, new FakeCurrentUser(2));
        var result = await handler.Handle(
            new CreateReservationCommand { EventId = hall.EventId, SeatIds = [hall.SeatId] },
            CancellationToken.None);

        // Assert: buyer 2 got the seat with the price from the price list...
        Assert.Equal(hall.SeatId, Assert.Single(result.Seats).SeatId);
        Assert.Equal(SeatPrice, result.TotalPrice);

        // ...and the old reservation was marked as expired and no longer holds the seat
        var old = await db.Reservations.Include(r => r.Seats).SingleAsync(r => r.MarketUserId == 1);
        Assert.Equal(ReservationStatus.Expired, old.Status);
        Assert.All(old.Seats, s => Assert.False(s.IsActive));
        Assert.Equal(1, await db.ReservationSeats.CountAsync(x => x.IsActive));
    }

    private sealed class FakeCurrentUser(int userId) : IAppCurrentUser
    {
        public int? UserId => userId;
        public string? Email => null;
        public bool IsAuthenticated => true;
        public bool IsAdmin => false;
        public bool IsOrganizer => false;
        public bool IsScanner => false;
    }
}