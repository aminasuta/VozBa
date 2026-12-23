using Market.Domain.Entities.Railway;

namespace Market.Infrastructure.Database.Configurations.Railway;

public class TrainConfiguration : IEntityTypeConfiguration<TrainEntity>
{
    public void Configure(EntityTypeBuilder<TrainEntity> builder)
    {
        builder.ToTable("Trains");

        builder.Property(x => x.Number)
            .IsRequired()
            .HasMaxLength(TrainEntity.Constraints.NumberMaxLength);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(TrainEntity.Constraints.NameMaxLength);

        builder.HasIndex(x => x.Number)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}