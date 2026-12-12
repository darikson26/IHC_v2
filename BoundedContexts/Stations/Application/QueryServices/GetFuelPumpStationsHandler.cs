using Cortex.Mediator.Queries;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Application.Queries;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Repositories;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Application.QueryServices;

public sealed class GetFuelPumpStationsHandler(IFuelPumpStationRepository repository)
    : IQueryHandler<GetFuelPumpStationsQuery, IReadOnlyList<FuelPumpStation>>
{
    public Task<IReadOnlyList<FuelPumpStation>> Handle(
        GetFuelPumpStationsQuery query,
        CancellationToken cancellationToken) => repository.ListAsync(cancellationToken);
}
