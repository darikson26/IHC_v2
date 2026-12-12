using Microsoft.EntityFrameworkCore;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Repositories;
using Repsol.ServiceStations.u202422620.Shared.Infrastructure.Persistence;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Infrastructure.Persistence;

public sealed class FuelPumpStationRepository(AppDbContext context) : IFuelPumpStationRepository
{
    public Task<FuelPumpStation?> FindByIdAsync(int id, CancellationToken cancellationToken) =>
        context.FuelPumpStations.AsNoTracking().SingleOrDefaultAsync(station => station.Id == id, cancellationToken);

    public async Task<IReadOnlyList<FuelPumpStation>> ListAsync(CancellationToken cancellationToken) =>
        await context.FuelPumpStations.AsNoTracking().OrderBy(station => station.Id).ToListAsync(cancellationToken);

    public async Task<bool> TrySetActiveDispenseAsync(
        int stationId,
        Guid dispenseId,
        DateTime updatedAt,
        CancellationToken cancellationToken)
    {
        var affectedRows = await context.FuelPumpStations
            .Where(station => station.Id == stationId && station.ActiveDispenseId == null)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(station => station.ActiveDispenseId, dispenseId)
                    .SetProperty(station => station.UpdatedAt, updatedAt),
                cancellationToken);

        return affectedRows == 1;
    }
}
