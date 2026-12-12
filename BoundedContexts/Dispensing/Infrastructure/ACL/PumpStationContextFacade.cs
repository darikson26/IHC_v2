using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Application.ACL;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Enums;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Repositories;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Infrastructure.ACL;

public sealed class PumpStationContextFacade(IFuelPumpStationRepository repository) : IPumpStationContextFacade
{
    public async Task<PumpStationDispenseState?> GetDispenseStateAsync(
        int pumpStationId,
        CancellationToken cancellationToken)
    {
        var station = await repository.FindByIdAsync(pumpStationId, cancellationToken);
        return station is null
            ? null
            : new PumpStationDispenseState(
                station.AvailabilityState == StationAvailabilityState.Operational,
                station.CanAcceptDispense());
    }
}
