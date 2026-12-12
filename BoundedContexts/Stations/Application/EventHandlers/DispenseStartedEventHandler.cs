using System.Net;
using Cortex.Mediator.Notifications;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Repositories;
using Repsol.ServiceStations.u202422620.Shared.Application.Events;
using Repsol.ServiceStations.u202422620.Shared.Domain.Exceptions;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Application.EventHandlers;

public sealed class DispenseStartedEventHandler(IFuelPumpStationRepository repository)
    : INotificationHandler<DispenseStartedEvent>
{
    public async Task Handle(DispenseStartedEvent notification, CancellationToken cancellationToken)
    {
        var updated = await repository.TrySetActiveDispenseAsync(
            notification.PumpStationId,
            notification.DispenseId,
            DateTime.UtcNow,
            cancellationToken);

        if (!updated)
        {
            throw new BusinessRuleException("DispenseAlreadyInProgress", (int)HttpStatusCode.Conflict);
        }
    }
}
