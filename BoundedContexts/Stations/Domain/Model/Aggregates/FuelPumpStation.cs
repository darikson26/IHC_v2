using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Enums;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.ValueObjects;
using Repsol.ServiceStations.u202422620.Shared.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;

public sealed class FuelPumpStation : AuditableAggregateRoot
{
    private FuelPumpStation()
    {
        CalibrationWindow = null!;
    }

    private FuelPumpStation(
        int id,
        string serialCode,
        string nozzleStandard,
        CalibrationWindow calibrationWindow)
    {
        Id = id;
        SerialCode = serialCode;
        NozzleStandard = nozzleStandard;
        CalibrationWindow = calibrationWindow;
    }

    public string SerialCode { get; private set; } = string.Empty;
    public string NozzleStandard { get; private set; } = string.Empty;
    public CalibrationWindow CalibrationWindow { get; private set; }
    public DateOnly StartDate => CalibrationWindow.StartDate;
    public DateOnly EndDate => CalibrationWindow.EndDate;
    public Guid? ActiveDispenseId { get; private set; }
    public StationAvailabilityState AvailabilityState =>
        CalibrationWindow.Contains(DateOnly.FromDateTime(DateTime.UtcNow))
            ? StationAvailabilityState.Operational
            : StationAvailabilityState.CalibrationDue;

    public bool CanAcceptDispense() => ActiveDispenseId is null;

    public static FuelPumpStation Create(
        int id,
        string serialCode,
        string nozzleStandard,
        DateOnly startDate,
        DateOnly endDate)
    {
        if (string.IsNullOrWhiteSpace(serialCode) || serialCode.Length > 24)
        {
            throw new ArgumentException("SerialCode must contain between 1 and 24 characters.", nameof(serialCode));
        }

        if (string.IsNullOrWhiteSpace(nozzleStandard) || nozzleStandard.Length > 20)
        {
            throw new ArgumentException("NozzleStandard must contain between 1 and 20 characters.", nameof(nozzleStandard));
        }

        if (endDate < startDate)
        {
            throw new ArgumentException("EndDate must not precede StartDate.", nameof(endDate));
        }

        return new FuelPumpStation(id, serialCode, nozzleStandard, new CalibrationWindow(startDate, endDate));
    }
}
