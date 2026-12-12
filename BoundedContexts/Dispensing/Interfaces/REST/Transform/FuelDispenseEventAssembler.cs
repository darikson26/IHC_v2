using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Interfaces.REST.Resources;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Interfaces.REST.Transform;

public static class FuelDispenseEventAssembler
{
    public static FuelDispenseEventResource ToResource(FuelDispenseEvent dispenseEvent) => new(
        dispenseEvent.Id,
        dispenseEvent.PumpStationId,
        dispenseEvent.VolumeLiters,
        dispenseEvent.UnitPricePerLiter,
        Math.Round(dispenseEvent.VolumeLiters * dispenseEvent.UnitPricePerLiter, 2),
        dispenseEvent.AttendantCode,
        dispenseEvent.DispenseStatus.ToString(),
        dispenseEvent.StartedAt);
}
