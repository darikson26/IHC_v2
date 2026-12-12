using Cortex.Mediator.Commands;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Application.Commands;

public sealed record StartFuelDispenseCommand(
    int PumpStationId,
    decimal VolumeLiters,
    decimal UnitPricePerLiter,
    string AttendantCode,
    string DispenseStatus,
    DateTime StartedAt) : ICommand<FuelDispenseEvent>;
