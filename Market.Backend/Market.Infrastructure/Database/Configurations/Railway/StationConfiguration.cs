using Market.Domain.Entities.Railway;

namespace Market.Infrastructure.Database.Configurations.Railway;

public class StationConfiguration : IEntityTypeConfiguration<StationEntity>
{
    public void Configure(EntityTypeBuilder<StationEntity> builder)
    {
        builder.ToTable("Stations");

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(StationEntity.Constraints.NameMaxLength);

        builder.Property(x => x.City)
            .IsRequired()
            .HasMaxLength(StationEntity.Constraints.CityMaxLength);

        builder.Property(x => x.Latitude).HasPrecision(9, 6);
        builder.Property(x => x.Longitude).HasPrecision(9, 6);

        // Station names are unique among non-deleted rows (soft delete)
        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}