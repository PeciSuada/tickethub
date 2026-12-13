using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Settings;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<ProductEntity> Products { get; }
    DbSet<ProductCategoryEntity> ProductCategories { get; }
    DbSet<EventCategoryEntity> EventCategories { get; }
    DbSet<OrganizerEntity> Organizers { get; }
    DbSet<EventEntity> Events { get; }
    DbSet<EventPriceEntity> EventPrices { get; }
    DbSet<SectorEntity> Sectors { get; }
    DbSet<SeatEntity> Seats { get; }
    DbSet<SeatCategoryEntity> SeatCategories { get; }
    DbSet<CityEntity> Cities { get; }
    DbSet<VenueEntity> Venues { get; }
    DbSet<PromotionEntity> Promotions { get; }
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<OrderEntity> Orders{ get; }
    DbSet<OrderItemEntity> OrderItems { get; }

    DbSet<ReservationEntity> Reservations { get; }
    DbSet<ReservationSeatEntity> ReservationSeats { get; }
    DbSet<PromoCodeEntity> PromoCodes { get; }
    DbSet<OrderSeatEntity> OrderSeats { get; }
    DbSet<PaymentEntity> Payments { get; }
    DbSet<TicketEntity> Tickets { get; }

    DbSet<AppSettingEntity> AppSettings { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
