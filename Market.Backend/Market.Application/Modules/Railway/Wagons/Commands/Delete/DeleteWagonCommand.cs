namespace Market.Application.Modules.Railway.Wagons.Commands.Delete;

public sealed class DeleteWagonCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}