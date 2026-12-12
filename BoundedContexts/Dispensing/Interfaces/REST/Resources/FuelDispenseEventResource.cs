namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Interfaces.REST.Resources;

public sealed record FuelDispenseEventResource(
    int Id,
    int PumpStationId,
    decimal VolumeLiters,
    decimal UnitPricePerLiter,
    decimal TotalAmountCharged,
    string AttendantCode,
    string DispenseStatus,
    DateTime StartedAt);
