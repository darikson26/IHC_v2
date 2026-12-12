using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Repositories;
using Repsol.ServiceStations.u202422620.Shared.Infrastructure.Persistence;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Infrastructure.Persistence;

public sealed class FuelDispenseEventRepository(AppDbContext context) : IFuelDispenseEventRepository
{
    public Task AddAsync(FuelDispenseEvent dispenseEvent, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        context.FuelDispenseEvents.Add(dispenseEvent);
        return Task.CompletedTask;
    }
}
