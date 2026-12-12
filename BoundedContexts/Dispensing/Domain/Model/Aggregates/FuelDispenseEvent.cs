using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Enums;
using Repsol.ServiceStations.u202422620.Shared.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Aggregates;

public sealed class FuelDispenseEvent : AuditableAggregateRoot
{
    private FuelDispenseEvent()
    {
        AttendantCode = string.Empty;
    }

    private FuelDispenseEvent(
        int pumpStationId,
        Guid dispenseId,
        decimal volumeLiters,
        decimal unitPricePerLiter,
        string attendantCode,
        DispenseStatus dispenseStatus,
        DateTime startedAt)
    {
        PumpStationId = pumpStationId;
        DispenseId = dispenseId;
        VolumeLiters = volumeLiters;
        UnitPricePerLiter = unitPricePerLiter;
        AttendantCode = attendantCode;
        DispenseStatus = dispenseStatus;
        StartedAt = startedAt;
    }

    public int PumpStationId { get; private set; }
    public Guid DispenseId { get; private set; }
    public decimal VolumeLiters { get; private set; }
    public decimal UnitPricePerLiter { get; private set; }
    public string AttendantCode { get; private set; }
    public DispenseStatus DispenseStatus { get; private set; }
    public DateTime StartedAt { get; private set; }

    public static FuelDispenseEvent Create(
        int pumpStationId,
        decimal volumeLiters,
        decimal unitPricePerLiter,
        string attendantCode,
        DispenseStatus dispenseStatus,
        DateTime startedAt) => new(
            pumpStationId,
            Guid.NewGuid(),
            volumeLiters,
            unitPricePerLiter,
            attendantCode,
            dispenseStatus,
            DateTime.SpecifyKind(startedAt, DateTimeKind.Utc));
}
