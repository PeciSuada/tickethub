using Market.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder
            .ToTable("Orders");

        builder
            .Property(x => x.ReferenceNumber)
            .HasMaxLength(OrderEntity.Constraints.ReferenceMaxLength);

        // Payment data of a ticket order (all optional: the old product orders do not have them).
        builder.Property(x => x.Currency).HasMaxLength(PaymentEntity.Constraints.CurrencyLength);
        builder.Property(x => x.CurrencyAmount).HasPrecision(18, 2);
        builder.Property(x => x.PromoDiscountAmount).HasPrecision(18, 2);
        builder.Property(x => x.ExchangeRateToBase).HasPrecision(18, 6);
        builder
            .Property(x => x.RateDateUtc)
            .HasConversion(v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        builder
            .HasOne(x => x.Reservation)
            .WithMany()
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Event)
            .WithMany()
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.PromoCode)
            .WithMany()
            .HasForeignKey(x => x.PromoCodeId)
            .OnDelete(DeleteBehavior.Restrict);

        // A reservation can be paid only once.
        builder
            .HasIndex(x => x.ReservationId)
            .IsUnique()
            .HasFilter("[ReservationId] IS NOT NULL AND [IsDeleted] = 0");

        builder
          .HasOne(x => x.MarketUser)
          .WithMany() // ako nemamo navigaciju, onda stavimo samo WithMany()
          .HasForeignKey(x => x.MarketUserId)
          // Restrict — the database rejects a hard DELETE of a user that has orders.
          // Soft delete (IsDeleted = true) is an UPDATE and never reaches this FK rule.
          .OnDelete(DeleteBehavior.Restrict);

    }
}
