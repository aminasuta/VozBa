using Market.Application.Modules.Railway.Departures.Commands.Create;
using Market.Application.Modules.Railway.Departures.Commands.Delete;
using Market.Application.Modules.Railway.Departures.Commands.Update;
using Market.Application.Modules.Railway.Departures.Queries.GetById;
using Market.Application.Modules.Railway.Departures.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)] 
public class DeparturesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListDeparturesQueryDto>> List([FromQuery] ListDeparturesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetDepartureByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetDepartureByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateDepartureCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateDepartureCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteDepartureCommand { Id = id }, ct);
    }
}