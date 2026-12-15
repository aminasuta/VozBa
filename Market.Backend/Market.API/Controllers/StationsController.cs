using Market.Application.Modules.Railway.Stations.Queries.List;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class StationsController(ISender sender) : ControllerBase
{
    // Anonymous visitors can search departures, so the station list is public.
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListStationsQueryDto>> List([FromQuery] ListStationsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}