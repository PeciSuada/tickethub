using Market.Domain.Entities.Identity;

namespace Market.Infrastructure.Database.Configurations.Catalog;

public class EventConfiguration : IEntityTypeConfiguration<EventEntity>
{
    public void Configure(EntityTypeBuilder<EventEntity> builder)
    {
        builder
            .ToTable("Events");

        builder
            .Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(EventEntity.Constraints.TitleMaxLength);

        builder
            .Property(x => x.Description)
            .HasMaxLength(EventEntity.Constraints.DescriptionMaxLength);

        builder
            .Property(x => x.ImageUrl)
            .HasMaxLength(EventEntity.Constraints.ImageUrlMaxLength);

        // SQL Server returns DateTime with Kind "Unspecified". The converter marks the values as UTC,
        // so the API serializes them with the "Z" suffix and the browser shows the correct local time.
        builder
            .Property(x => x.StartsAtUtc)
            .IsRequired()
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        builder
            .Property(x => x.EndsAtUtc)
            .IsRequired()
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        // The enum is stored as a number (0 = Draft, 1 = Published, 2 = Cancelled).
        builder
            .Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        // The parents cannot be removed by the database while an event still points to them.
        builder
            .HasOne(x => x.Organizer)
            .WithMany()
            .HasForeignKey(x => x.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.EventCategory)
            .WithMany()
            .HasForeignKey(x => x.EventCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Venue)
            .WithMany()
            .HasForeignKey(x => x.VenueId)
            .OnDelete(DeleteBehavior.Restrict);

        // "My events" and the venue overlap check are the most frequent queries.
        builder.HasIndex(x => x.OrganizerId);
        builder.HasIndex(x => new { x.VenueId, x.StartsAtUtc });
    }
}