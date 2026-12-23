using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Railway.Trains.Commands.Create;

public sealed class CreateTrainCommandValidator : AbstractValidator<CreateTrainCommand>
{
    public CreateTrainCommandValidator()
    {
        RuleFor(x => x.Number)
            .NotEmpty().WithMessage("Broj voza je obavezan.")
            .MaximumLength(TrainEntity.Constraints.NumberMaxLength)
            .WithMessage($"Broj voza može imati najviše {TrainEntity.Constraints.NumberMaxLength} znakova.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(TrainEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {TrainEntity.Constraints.NameMaxLength} znakova.");
    }
}