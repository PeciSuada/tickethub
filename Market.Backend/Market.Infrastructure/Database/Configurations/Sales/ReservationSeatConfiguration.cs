using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class ReservationSeatConfiguration : IEntityTypeConfiguration<ReservationSeatEntity>
{
    public void Configure(EntityTypeBuilder<ReservationSeatEntity> builder)
    {
        builder
            .ToTable("ReservationSeats");

        builder
            .Property(x => x.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder
            .Property(x => x.IsActive)
            .IsRequired();

        builder
            .HasOne(x => x.Reservation)
            .WithMany(r => r.Seats)
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Event)
            .WithMany()
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Seat)
            .WithMany()
            .HasForeignKey(x => x.SeatId)
            .OnDelete(DeleteBehavior.Restrict);

        // The database itself prevents a double booking: a seat of an event can be in only ONE active reservation.
        // Two buyers who click at the same moment cannot both succeed, the second insert violates this index.
        // The filter ignores released (inactive) and soft-deleted rows.
        builder
            .HasIndex(x => new { x.EventId, x.SeatId })
            .IsUnique()
            .HasFilter("[IsActive] = 1 AND [IsDeleted] = 0");
    }
}