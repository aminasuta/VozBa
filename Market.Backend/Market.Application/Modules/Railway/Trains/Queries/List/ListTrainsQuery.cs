namespace Market.Application.Modules.Railway.Trains.Queries.List;

public sealed class ListTrainsQuery : BasePagedQuery<ListTrainsQueryDto>
{
    public string? Search { get; init; }
}