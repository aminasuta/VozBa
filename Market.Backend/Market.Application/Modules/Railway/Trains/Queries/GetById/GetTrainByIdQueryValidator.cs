namespace Market.Application.Modules.Railway.Trains.Queries.GetById;

public sealed class GetTrainByIdQueryValidator : AbstractValidator<GetTrainByIdQuery>
{
    public GetTrainByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj.");
    }
}