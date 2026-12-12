using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Repositories;

public interface IFuelDispenseEventRepository
{
    Task AddAsync(FuelDispenseEvent dispenseEvent, CancellationToken cancellationToken);
}
