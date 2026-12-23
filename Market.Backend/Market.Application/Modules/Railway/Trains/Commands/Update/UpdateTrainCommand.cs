namespace Market.Application.Modules.Railway.Trains.Commands.Update;

public sealed class UpdateTrainCommand : IRequest<Unit>
{

    [JsonIgnore]
    public int Id { get; set; }
    public required string Number { get; set; }
    public required string Name { get; set; }
}