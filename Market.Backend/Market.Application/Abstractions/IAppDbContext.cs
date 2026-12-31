using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Railway;
using Market.Domain.Entities.Sales;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<ProductEntity> Products { get; }
    DbSet<ProductCategoryEntity> ProductCategories { get; }
    DbSet<PromotionEntity> Promotions { get; }
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<OrderEntity> Orders{ get; }
    DbSet<OrderItemEntity> OrderItems { get; }
    DbSet<StationEntity> Stations { get; }
    DbSet<TrainEntity> Trains { get; }
    DbSet<AppSettingsEntity> AppSettings { get; }
    DbSet<WagonEntity> Wagons { get; }
    DbSet<SeatEntity> Seats { get; }
    DbSet<DepartureEntity> Departures { get; }
    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
