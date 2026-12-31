namespace Market.Application.Modules.Railway.Departures.Queries.GetById;

public sealed class GetDepartureByIdQuery : IRequest<GetDepartureByIdQueryDto>
{
    public required int Id { get; init; }
}