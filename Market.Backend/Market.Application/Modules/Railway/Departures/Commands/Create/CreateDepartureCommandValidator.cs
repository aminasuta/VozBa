using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Railway.Departures.Commands.Create;

public sealed class CreateDepartureCommandValidator : AbstractValidator<CreateDepartureCommand>
{
    public CreateDepartureCommandValidator()
    {
        RuleFor(x => x.TrainId).GreaterThan(0).WithMessage("Voz je obavezan.");
        RuleFor(x => x.FromStationId).GreaterThan(0).WithMessage("Polazna stanica je obavezna.");
        RuleFor(x => x.ToStationId).GreaterThan(0).WithMessage("Odredišna stanica je obavezna.");

        RuleFor(x => x.ToStationId)
            .NotEqual(x => x.FromStationId)
            .WithMessage("Polazna i odredišna stanica moraju biti različite.");

        RuleFor(x => x.ArrivalAtUtc)
            .GreaterThan(x => x.DepartureAtUtc)
            .WithMessage("Dolazak mora biti nakon polaska.");

        RuleFor(x => x)
            .Must(x => (x.ArrivalAtUtc - x.DepartureAtUtc).TotalHours <= DepartureEntity.Constraints.MaxTravelHours)
            .WithName(nameof(CreateDepartureCommand.ArrivalAtUtc))
            .WithMessage($"Vožnja može trajati najviše {DepartureEntity.Constraints.MaxTravelHours} sata.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Cijena mora biti veća od 0.")
            .LessThanOrEqualTo(DepartureEntity.Constraints.MaxPrice)
            .WithMessage($"Cijena može biti najviše {DepartureEntity.Constraints.MaxPrice} KM.")
            .PrecisionScale(DepartureEntity.Constraints.PricePrecision, DepartureEntity.Constraints.PriceScale, ignoreTrailingZeros: true)
            .WithMessage("Cijena može imati najviše 2 decimale.");
    }
}