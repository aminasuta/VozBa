namespace Market.Application.Modules.Railway.Wagons.Queries.List;

public sealed class ListWagonsQuery : BasePagedQuery<ListWagonsQueryDto>
{
   
    public int TrainId { get; init; }

    public int? Class { get; init; }
}