namespace Market.Application.Modules.Railway.Departures.Queries.GetById;

public sealed class GetDepartureByIdQueryValidator : AbstractValidator<GetDepartureByIdQuery>
{
    public GetDepartureByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj.");
    }
}