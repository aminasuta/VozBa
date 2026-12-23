namespace Market.Application.Modules.Railway.Trains.Queries.GetById;

public sealed class GetTrainByIdQuery : IRequest<GetTrainByIdQueryDto>
{
    public required int Id { get; init; }
}