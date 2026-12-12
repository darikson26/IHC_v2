namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.ValueObjects;

public sealed record CalibrationWindow(DateOnly StartDate, DateOnly EndDate)
{
    public bool Contains(DateOnly date) => StartDate <= date && date <= EndDate;
}
