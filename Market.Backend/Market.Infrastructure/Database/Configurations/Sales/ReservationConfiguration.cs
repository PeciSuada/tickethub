using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class ReservationConfiguration : IEntityTypeConfiguration<ReservationEntity>
{
    public void Configure(EntityTypeBuilder<ReservationEntity> builder)
    {
        builder
            .ToTable("Reservations");

        // SQL Server returns DateTime with Kind "Unspecified". The converter marks the value as UTC,
        // so the API serializes it with the "Z" suffix and the browser counts down to the correct moment.
        builder
            .Property(x => x.ExpiresAtUtc)
            .IsRequired()
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        // The enum is stored as a number (0 = Active, 1 = Cancelled, 2 = Expired, 3 = Completed).
        builder
            .Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        builder
            .HasOne(x => x.MarketUser)
            .WithMany()
            .HasForeignKey(x => x.MarketUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Event)
            .WithMany()
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        // "My active reservation of this event" and the release of expired reservations are the frequent queries.
        builder.HasIndex(x => new { x.MarketUserId, x.EventId });
        builder.HasIndex(x => new { x.Status, x.ExpiresAtUtc });
    }
}