using Market.Domain.Entities.Settings;

namespace Market.Infrastructure.Database.Configurations.Settings;

public class AppSettingConfiguration : IEntityTypeConfiguration<AppSettingEntity>
{
    public void Configure(EntityTypeBuilder<AppSettingEntity> builder)
    {
        builder
            .ToTable("AppSettings");

        builder
            .Property(x => x.Key)
            .IsRequired()
            .HasMaxLength(AppSettingEntity.Constraints.KeyMaxLength);

        builder
            .Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(AppSettingEntity.Constraints.ValueMaxLength);

        // A setting exists once. The filter ignores soft-deleted rows.
        builder
            .HasIndex(x => x.Key)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}