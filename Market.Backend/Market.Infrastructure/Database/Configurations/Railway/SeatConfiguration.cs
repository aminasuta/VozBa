using Market.Domain.Entities.Railway;

namespace Market.Infrastructure.Database.Configurations.Railway;

public class SeatConfiguration : IEntityTypeConfiguration<SeatEntity>
{
    public void Configure(EntityTypeBuilder<SeatEntity> builder)
    {
        builder.ToTable("Seats");

        builder.Property(x => x.Number).IsRequired();

        builder.HasOne(x => x.Wagon)
            .WithMany(w => w.Seats)
            .HasForeignKey(x => x.WagonId)
            .OnDelete(DeleteBehavior.Restrict);

        // A seat number is unique inside one wagon (among non-deleted rows)
        builder.HasIndex(x => new { x.WagonId, x.Number })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}