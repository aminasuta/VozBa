namespace Market.Application.Modules.Railway.Wagons.Queries.GetById;

public sealed class GetWagonByIdQueryValidator : AbstractValidator<GetWagonByIdQuery>
{
    public GetWagonByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj.");
    }
}