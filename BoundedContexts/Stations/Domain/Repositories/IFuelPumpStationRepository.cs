using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Repositories;

public interface IFuelPumpStationRepository
{
    Task<FuelPumpStation?> FindByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<FuelPumpStation>> ListAsync(CancellationToken cancellationToken);
    Task<bool> TrySetActiveDispenseAsync(int stationId, Guid dispenseId, DateTime updatedAt, CancellationToken cancellationToken);
}
