using Cortex.Mediator.Queries;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Application.Queries;

public sealed record GetFuelPumpStationsQuery : IQuery<IReadOnlyList<FuelPumpStation>>;
