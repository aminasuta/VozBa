using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Railway;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Static (reference) data that every environment needs, including production.
/// It is written into the migration with <c>HasData</c>, so it needs fixed Ids and fixed dates
/// (a value such as <c>DateTime.UtcNow</c> would change the model and create a new migration every time).
/// Demo data for development belongs in <see cref="DynamicDataSeeder"/>.
/// </summary>
public static class StaticDataSeeder
{
    private static readonly DateTime SeedDateUtc = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedCurrencies(modelBuilder);
        SeedStations(modelBuilder);
        SeedAppSettings(modelBuilder);
    }

    private static void SeedAppSettings(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppSettingsEntity>().HasData(
            new AppSettingsEntity
            {
                Id = AppSettingsEntity.SingletonId,
                CheckInOpensHoursBeforeDeparture = 24,
                CheckInClosesHoursBeforeDeparture = 1,
                CancellationDeadlineHours = 12,
                RefundPercentage = 80,
                MaxTicketsPerPurchase = 5,
                DefaultCurrencyId = 1, // BAM (see SeedCurrencies)
                CreatedAtUtc = SeedDateUtc
            });
    }

    private static void SeedStations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StationEntity>().HasData(
           new StationEntity { Id = 1, Name = "Sarajevo", City = "Sarajevo", Latitude = 43.860600m, Longitude = 18.398500m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 2, Name = "Visoko", City = "Visoko", Latitude = 43.988600m, Longitude = 18.178500m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 3, Name = "Kakanj", City = "Kakanj", Latitude = 44.129000m, Longitude = 18.122800m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 4, Name = "Zenica", City = "Zenica", Latitude = 44.201900m, Longitude = 17.908700m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 5, Name = "Zavidovići", City = "Zavidovići", Latitude = 44.445800m, Longitude = 18.150000m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 6, Name = "Maglaj", City = "Maglaj", Latitude = 44.546500m, Longitude = 18.101800m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 7, Name = "Doboj", City = "Doboj", Latitude = 44.731200m, Longitude = 18.085800m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 8, Name = "Konjic", City = "Konjic", Latitude = 43.652400m, Longitude = 17.961600m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 9, Name = "Jablanica", City = "Jablanica", Latitude = 43.660000m, Longitude = 17.761000m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 10, Name = "Mostar", City = "Mostar", Latitude = 43.343600m, Longitude = 17.812400m, CreatedAtUtc = SeedDateUtc },
           new StationEntity { Id = 11, Name = "Čapljina", City = "Čapljina", Latitude = 43.120900m, Longitude = 17.684700m, CreatedAtUtc = SeedDateUtc });
    }

    /// <summary>
    /// Currencies and the fixed EUR rate. Rates of the other currencies change every day,
    /// so they are not reference data: in development they come from <see cref="DynamicDataSeeder"/>,
    /// otherwise the administrator enters them (or enables the exchange rate provider).
    /// </summary>
    private static void SeedCurrencies(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CurrencyEntity>().HasData(
            new CurrencyEntity { Id = 1, Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 2, Code = "EUR", Name = "Euro", Symbol = "€", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 3, Code = "USD", Name = "Američki dolar", Symbol = "$", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 4, Code = "CHF", Name = "Švicarski franak", Symbol = "CHF", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 5, Code = "GBP", Name = "Britanska funta", Symbol = "£", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 6, Code = "RSD", Name = "Srpski dinar", Symbol = "RSD", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc });

        // The KM has been pegged to the euro since 1999 (currency board): 1 EUR = 1.95583 KM.
        modelBuilder.Entity<ExchangeRateEntity>().HasData(
            new ExchangeRateEntity
            {
                Id = 1,
                CurrencyId = 2,
                RateToBase = ExchangeRateEntity.EurRateToBam,
                ValidFromUtc = new DateTime(1999, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Source = "CBBiH (fiksni kurs)",
                CreatedAtUtc = SeedDateUtc
            });
    }
}
