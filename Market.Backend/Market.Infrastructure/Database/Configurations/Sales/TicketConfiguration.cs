using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class TicketConfiguration : IEntityTypeConfiguration<TicketEntity>
{
    public void Configure(EntityTypeBuilder<TicketEntity> builder)
    {
        builder
            .ToTable("Tickets");

        builder
            .Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(TicketEntity.Constraints.CodeLength);

        builder
            .Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        // SQL Server returns DateTime with Kind "Unspecified"; the converter marks the value as UTC (the API sends "Z").
        builder
            .Property(x => x.UsedAtUtc)
            .HasConversion(v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        builder
            .HasOne(x => x.Order)
            .WithMany(o => o.Tickets)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.OrderSeat)
            .WithMany()
            .HasForeignKey(x => x.OrderSeatId)
            .OnDelete(DeleteBehavior.Restrict);

        // The code is looked up at the entrance, and no two tickets can ever have the same code.
        builder
            .HasIndex(x => x.Code)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // One ticket per sold seat.
        builder
            .HasIndex(x => x.OrderSeatId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.OrderId);
    }
}