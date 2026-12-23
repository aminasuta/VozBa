namespace Market.Application.Modules.Railway.Wagons.Queries.GetById;

public sealed class GetWagonByIdQuery : IRequest<GetWagonByIdQueryDto>
{
    public required int Id { get; init; }
}