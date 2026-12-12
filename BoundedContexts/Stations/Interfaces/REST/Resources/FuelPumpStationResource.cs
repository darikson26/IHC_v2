namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Interfaces.REST.Resources;

public sealed record FuelPumpStationResource(
    int Id,
    string SerialCode,
    string NozzleStandard,
    DateOnly StartDate,
    DateOnly EndDate,
    CalibrationWindowResource CalibrationWindow,
    Guid? ActiveDispenseId,
    string AvailabilityState);

public sealed record CalibrationWindowResource(DateOnly StartDate, DateOnly EndDate);
