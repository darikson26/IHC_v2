using Cortex.Mediator;
using Microsoft.AspNetCore.Mvc;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Application.Queries;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Interfaces.REST.Resources;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Interfaces.REST.Transform;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/fuel-pump-stations")]
[Produces("application/json")]
public sealed class FuelPumpStationsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FuelPumpStationResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<FuelPumpStationResource>>> GetAll(CancellationToken cancellationToken)
    {
        var stations = await mediator.QueryAsync(new GetFuelPumpStationsQuery(), cancellationToken);
        var response = stations.Select(FuelPumpStationAssembler.ToResource).ToArray();
        return Ok(response);
    }
}
