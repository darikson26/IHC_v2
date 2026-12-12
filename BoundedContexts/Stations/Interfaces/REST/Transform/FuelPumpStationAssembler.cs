using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Interfaces.REST.Resources;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Interfaces.REST.Transform;

public static class FuelPumpStationAssembler
{
    public static FuelPumpStationResource ToResource(FuelPumpStation station) => new(
        station.Id,
        station.SerialCode,
        station.NozzleStandard,
        station.StartDate,
        station.EndDate,
        new CalibrationWindowResource(station.CalibrationWindow.StartDate, station.CalibrationWindow.EndDate),
        station.ActiveDispenseId,
        station.AvailabilityState.ToString());
}
