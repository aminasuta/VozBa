using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Railway.Wagons.Commands.Update;

public sealed class UpdateWagonCommandValidator : AbstractValidator<UpdateWagonCommand>
{
    public UpdateWagonCommandValidator()
    {
        RuleFor(x => x.Number)
            .InclusiveBetween(1, WagonEntity.Constraints.MaxNumber)
            .WithMessage($"Broj vagona mora biti između 1 i {WagonEntity.Constraints.MaxNumber}.");

        RuleFor(x => x.Class)
            .InclusiveBetween(WagonEntity.Constraints.MinClass, WagonEntity.Constraints.MaxClass)
            .WithMessage("Razred mora biti 1 ili 2.");

        RuleFor(x => x.SeatCount)
            .InclusiveBetween(1, WagonEntity.Constraints.MaxSeats)
            .WithMessage($"Broj mjesta mora biti između 1 i {WagonEntity.Constraints.MaxSeats}.");
    }
}