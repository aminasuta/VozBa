using Market.Domain.Entities.Railway;

namespace Market.Infrastructure.Database.Configurations.Railway;

public class WagonConfiguration : IEntityTypeConfiguration<WagonEntity>
{
    public void Configure(EntityTypeBuilder<WagonEntity> builder)
    {
        builder.ToTable("Wagons");

        builder.Property(x => x.Number).IsRequired();
        builder.Property(x => x.Class).IsRequired();

        builder.HasOne(x => x.Train)
            .WithMany(t => t.Wagons)
            .HasForeignKey(x => x.TrainId)
            .OnDelete(DeleteBehavior.Restrict);

        // A wagon number is unique inside one train (among non-deleted rows)
        builder.HasIndex(x => new { x.TrainId, x.Number })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}