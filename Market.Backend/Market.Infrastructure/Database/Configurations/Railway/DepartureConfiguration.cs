using Market.Domain.Entities.Railway;

namespace Market.Infrastructure.Database.Configurations.Railway;

public class DepartureConfiguration : IEntityTypeConfiguration<DepartureEntity>
{
    public void Configure(EntityTypeBuilder<DepartureEntity> builder)
    {
        builder.ToTable("Departures");

        builder.Property(x => x.DepartureAtUtc).IsRequired();
        builder.Property(x => x.ArrivalAtUtc).IsRequired();

        builder.Property(x => x.Price)
            .IsRequired()
            .HasPrecision(DepartureEntity.Constraints.PricePrecision, DepartureEntity.Constraints.PriceScale);

        builder.HasOne(x => x.Train)
            .WithMany()
            .HasForeignKey(x => x.TrainId)
            .OnDelete(DeleteBehavior.Restrict);

        // Two foreign keys to the same table (Stations): each needs its own relationship
        builder.HasOne(x => x.FromStation)
            .WithMany()
            .HasForeignKey(x => x.FromStationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ToStation)
            .WithMany()
            .HasForeignKey(x => x.ToStationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Fast search by route and date
        builder.HasIndex(x => new { x.FromStationId, x.ToStationId, x.DepartureAtUtc });
    }
}