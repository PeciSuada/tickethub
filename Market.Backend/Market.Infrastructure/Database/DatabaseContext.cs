using Market.Application.Abstractions;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Settings;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<ProductCategoryEntity> ProductCategories => Set<ProductCategoryEntity>();
    public DbSet<EventCategoryEntity> EventCategories => Set<EventCategoryEntity>();
    public DbSet<OrganizerEntity> Organizers => Set<OrganizerEntity>();
    public DbSet<EventEntity> Events => Set<EventEntity>();
    public DbSet<EventPriceEntity> EventPrices => Set<EventPriceEntity>();
    public DbSet<SectorEntity> Sectors => Set<SectorEntity>();
    public DbSet<SeatEntity> Seats => Set<SeatEntity>();
    public DbSet<SeatCategoryEntity> SeatCategories => Set<SeatCategoryEntity>();
    public DbSet<CityEntity> Cities => Set<CityEntity>();
    public DbSet<VenueEntity> Venues => Set<VenueEntity>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<PromotionEntity> Promotions => Set<PromotionEntity>();
    public DbSet<MarketUserEntity> Users => Set<MarketUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<PasswordResetTokenEntity> PasswordResetTokens => Set<PasswordResetTokenEntity>();

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();

    public DbSet<ReservationEntity> Reservations => Set<ReservationEntity>();
    public DbSet<ReservationSeatEntity> ReservationSeats => Set<ReservationSeatEntity>();
    public DbSet<PromoCodeEntity> PromoCodes => Set<PromoCodeEntity>();
    public DbSet<OrderSeatEntity> OrderSeats => Set<OrderSeatEntity>();
    public DbSet<PaymentEntity> Payments => Set<PaymentEntity>();
    public DbSet<TicketEntity> Tickets => Set<TicketEntity>();

    public DbSet<AppSettingEntity> AppSettings => Set<AppSettingEntity>();

    public DbSet<CurrencyEntity> Currencies => Set<CurrencyEntity>();
    public DbSet<ExchangeRateEntity> ExchangeRates => Set<ExchangeRateEntity>();

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}
