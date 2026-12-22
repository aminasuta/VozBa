using Market.Domain.Entities.Railway;

namespace Market.Infrastructure.Database.Configurations.Railway;

public class AppSettingsConfiguration : IEntityTypeConfiguration<AppSettingsEntity>
{
    public void Configure(EntityTypeBuilder<AppSettingsEntity> builder)
    {
        builder.ToTable("AppSettings");

        builder.Property(x => x.CheckInOpensHoursBeforeDeparture).IsRequired();
        builder.Property(x => x.CheckInClosesHoursBeforeDeparture).IsRequired();
        builder.Property(x => x.CancellationDeadlineHours).IsRequired();
        builder.Property(x => x.RefundPercentage).IsRequired();
        builder.Property(x => x.MaxTicketsPerPurchase).IsRequired();

        builder.HasOne(x => x.DefaultCurrency)
            .WithMany()
            .HasForeignKey(x => x.DefaultCurrencyId)
            // A currency used in settings cannot be hard-deleted
            .OnDelete(DeleteBehavior.Restrict);
    }
}