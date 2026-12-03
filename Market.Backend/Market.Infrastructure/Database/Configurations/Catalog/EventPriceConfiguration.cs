namespace Market.Infrastructure.Database.Configurations.Catalog;

public class EventPriceConfiguration : IEntityTypeConfiguration<EventPriceEntity>
{
    public void Configure(EntityTypeBuilder<EventPriceEntity> builder)
    {
        // The database itself refuses a price that is zero or negative (second line of defence after the validator).
        builder
            .ToTable("EventPrices", t => t.HasCheckConstraint("CK_EventPrices_Price_Positive", "[Price] > 0"));

        builder
            .Property(x => x.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder
            .HasOne(x => x.Event)
            .WithMany()
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.SeatCategory)
            .WithMany()
            .HasForeignKey(x => x.SeatCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // One price per seat category and event (soft deleted rows do not count).
        builder
            .HasIndex(x => new { x.EventId, x.SeatCategoryId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}