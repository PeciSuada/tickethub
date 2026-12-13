using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class OrderSeatConfiguration : IEntityTypeConfiguration<OrderSeatEntity>
{
    public void Configure(EntityTypeBuilder<OrderSeatEntity> builder)
    {
        builder
            .ToTable("OrderSeats");

        builder
            .Property(x => x.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder
            .HasOne(x => x.Order)
            .WithMany(o => o.Seats)
            .HasForeignKey(x => x.OrderId)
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

        // The database itself prevents a double sale: a seat of an event can be in only ONE active order.
        builder
            .HasIndex(x => new { x.EventId, x.SeatId })
            .IsUnique()
            .HasFilter("[IsActive] = 1 AND [IsDeleted] = 0");

        builder.HasIndex(x => x.OrderId);
    }
}