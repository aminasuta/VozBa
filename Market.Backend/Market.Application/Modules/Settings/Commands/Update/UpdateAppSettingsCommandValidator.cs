using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Settings.Commands.Update;

public sealed class UpdateAppSettingsCommandValidator : AbstractValidator<UpdateAppSettingsCommand>
{
    public UpdateAppSettingsCommandValidator()
    {
        const int maxHours = AppSettingsEntity.Constraints.MaxHoursBeforeDeparture;

        RuleFor(x => x.CheckInOpensHoursBeforeDeparture)
            .InclusiveBetween(1, maxHours)
            .WithMessage($"Otvaranje check-ina mora biti između 1 i {maxHours} sati prije polaska.");

        RuleFor(x => x.CheckInClosesHoursBeforeDeparture)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Zatvaranje check-ina ne može biti negativno.")
            .LessThan(x => x.CheckInOpensHoursBeforeDeparture)
            .WithMessage("Check-in se mora zatvoriti bliže polasku nego što se otvara.");

        RuleFor(x => x.CancellationDeadlineHours)
            .InclusiveBetween(0, maxHours)
            .WithMessage($"Rok za otkazivanje mora biti između 0 i {maxHours} sati prije polaska.");

        RuleFor(x => x.RefundPercentage)
            .InclusiveBetween(0, 100)
            .WithMessage("Procenat povrata mora biti između 0 i 100.");

        RuleFor(x => x.MaxTicketsPerPurchase)
            .InclusiveBetween(1, AppSettingsEntity.Constraints.MaxTicketsPerPurchase)
            .WithMessage($"Broj karata po kupovini mora biti između 1 i {AppSettingsEntity.Constraints.MaxTicketsPerPurchase}.");

        RuleFor(x => x.DefaultCurrencyCode)
            .NotEmpty().WithMessage("Zadana valuta je obavezna.")
            .Length(3).WithMessage("Kod valute ima 3 slova (npr. BAM).");
    }
}