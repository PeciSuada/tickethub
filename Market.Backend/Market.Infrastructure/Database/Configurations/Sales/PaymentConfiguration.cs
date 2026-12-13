using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class PaymentConfiguration : IEntityTypeConfiguration<PaymentEntity>
{
    public void Configure(EntityTypeBuilder<PaymentEntity> builder)
    {
        builder
            .ToTable("Payments");

        builder
            .Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        builder
            .Property(x => x.Currency)
            .IsRequired()
            .HasMaxLength(PaymentEntity.Constraints.CurrencyLength);

        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.AmountBase).HasPrecision(18, 2);
        builder.Property(x => x.RefundedAmount).HasPrecision(18, 2);
        builder.Property(x => x.ExchangeRateToBase).HasPrecision(18, 6);

        builder
            .Property(x => x.ProviderReference)
            .IsRequired()
            .HasMaxLength(PaymentEntity.Constraints.ProviderReferenceMaxLength);

        builder
            .Property(x => x.CardLast4)
            .HasMaxLength(PaymentEntity.Constraints.CardLast4Length);

        // SQL Server returns DateTime with Kind "Unspecified"; the converters mark the values as UTC (the API sends "Z").
        builder
            .Property(x => x.RateDateUtc)
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        builder
            .Property(x => x.PaidAtUtc)
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        builder
            .Property(x => x.RefundedAtUtc)
            .HasConversion(v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        builder
            .HasOne(x => x.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.OrderId);
    }
}