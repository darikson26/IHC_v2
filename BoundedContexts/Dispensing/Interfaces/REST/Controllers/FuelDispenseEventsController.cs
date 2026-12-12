using System.Globalization;
using Cortex.Mediator;
using Microsoft.AspNetCore.Mvc;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Application.Commands;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Interfaces.REST.Resources;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Interfaces.REST.Transform;
using Repsol.ServiceStations.u202422620.Shared.Interfaces.REST.Resources;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/fuel-dispenser-events")]
[Produces("application/json")]
public sealed class FuelDispenseEventsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(FuelDispenseEventResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResource), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResource), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResource), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<FuelDispenseEventResource>> Create(
        [FromBody] StartFuelDispenseRequest request,
        CancellationToken cancellationToken)
    {
        var command = new StartFuelDispenseCommand(
            request.PumpStationId,
            request.VolumeLiters,
            request.UnitPricePerLiter,
            request.AttendantCode,
            request.DispenseStatus,
            request.StartedAt);
        var result = await mediator.SendAsync(command, cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            var statusCode = result.StatusCode;
            var message = ApiMessageCatalog.GetMessage(
                result.ErrorCode ?? "UnexpectedError",
                CultureInfo.CurrentUICulture.Name);
            return StatusCode(statusCode, new ApiErrorResource(statusCode, message));
        }

        var response = FuelDispenseEventAssembler.ToResource(result.Value);
        return StatusCode(StatusCodes.Status201Created, response);
    }
}
