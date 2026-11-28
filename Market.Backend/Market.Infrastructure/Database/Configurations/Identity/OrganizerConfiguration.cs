using Market.Domain.Entities.Identity;

namespace Market.Infrastructure.Database.Configurations.Identity;

public class OrganizerConfiguration : IEntityTypeConfiguration<OrganizerEntity>
{
    public void Configure(EntityTypeBuilder<OrganizerEntity> builder)
    {
        builder
            .ToTable("Organizers");

        builder
            .Property(x => x.DisplayName)
            .IsRequired()
            .HasMaxLength(OrganizerEntity.Constraints.DisplayNameMaxLength);

        builder
            .Property(x => x.Description)
            .HasMaxLength(OrganizerEntity.Constraints.DescriptionMaxLength);

        builder
            .Property(x => x.ContactEmail)
            .HasMaxLength(OrganizerEntity.Constraints.ContactEmailMaxLength);

        builder
            .Property(x => x.PhoneNumber)
            .HasMaxLength(OrganizerEntity.Constraints.PhoneNumberMaxLength);

        builder
            .Property(x => x.WebsiteUrl)
            .HasMaxLength(OrganizerEntity.Constraints.WebsiteUrlMaxLength);

        // A user account cannot be removed by the database while it still has an organizer profile.
        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // One profile per user (soft deleted rows do not count).
        builder
            .HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}