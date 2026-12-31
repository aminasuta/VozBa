namespace Market.Application.Modules.Railway.Departures.Queries.List;

public sealed class ListDeparturesQuery : BasePagedQuery<ListDeparturesQueryDto>
{
    public int? FromStationId { get; init; }
    public int? ToStationId { get; init; }

    /// <summary>Departures from this moment (inclusive). The client sends local midnight as UTC.</summary>
    public DateTime? DepartureFromUtc { get; init; }

    /// <summary>Departures before this moment (exclusive).</summary>
    public DateTime? DepartureToUtc { get; init; }
}