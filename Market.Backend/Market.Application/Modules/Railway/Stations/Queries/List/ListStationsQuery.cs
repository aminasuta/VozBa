namespace Market.Application.Modules.Railway.Stations.Queries.List;

public sealed class ListStationsQuery : BasePagedQuery<ListStationsQueryDto>
{
    public string? Search { get; init; }
}