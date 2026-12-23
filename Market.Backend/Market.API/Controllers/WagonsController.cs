using Market.Application.Modules.Railway.Wagons.Commands.Create;
using Market.Application.Modules.Railway.Wagons.Commands.Delete;
using Market.Application.Modules.Railway.Wagons.Commands.Update;
using Market.Application.Modules.Railway.Wagons.Queries.GetById;
using Market.Application.Modules.Railway.Wagons.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)]
public class WagonsController(ISender sender) : ControllerBase
{
   
    [HttpGet]
    public async Task<PageResult<ListWagonsQueryDto>> List([FromQuery] ListWagonsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetWagonByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetWagonByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateWagonCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateWagonCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteWagonCommand { Id = id }, ct);
    }
}