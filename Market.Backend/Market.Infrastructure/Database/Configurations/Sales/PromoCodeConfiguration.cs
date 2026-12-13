using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class PromoCodeConfiguration : IEntityTypeConfiguration<PromoCodeEntity>
{
    public void Configure(EntityTypeBuilder<PromoCodeEntity> builder)
    {
        builder
            .ToTable("PromoCodes");

        builder
            .Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(PromoCodeEntity.Constraints.CodeMaxLength);

        // The UPDATE of a use contains "WHERE UsedCount = <value that was read>": a parallel use makes it fail (409), the limit cannot be exceeded.
        builder
            .Property(x => x.UsedCount)
            .IsConcurrencyToken();

        // SQL Server returns DateTime with Kind "Unspecified"; the converter marks the value as UTC (the API sends "Z").
        builder
            .Property(x => x.ValidFromUtc)
            .HasConversion(v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        builder
            .Property(x => x.ValidToUtc)
            .HasConversion(v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        builder
            .HasOne(x => x.Event)
            .WithMany()
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Organizer)
            .WithMany()
            .HasForeignKey(x => x.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);

        // One code once (a soft-deleted code does not block its name).
        builder
            .HasIndex(x => x.Code)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.OrganizerId);
    }
}