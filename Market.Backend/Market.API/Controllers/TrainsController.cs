using Market.Application.Modules.Railway.Trains.Commands.Create;
using Market.Application.Modules.Railway.Trains.Commands.Delete;
using Market.Application.Modules.Railway.Trains.Commands.Update;
using Market.Application.Modules.Railway.Trains.Queries.GetById;
using Market.Application.Modules.Railway.Trains.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)] 
public class TrainsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListTrainsQueryDto>> List([FromQuery] ListTrainsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetTrainByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetTrainByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateTrainCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateTrainCommand command, CancellationToken ct)
    {
        command.Id = id; 
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteTrainCommand { Id = id }, ct);
    }
}