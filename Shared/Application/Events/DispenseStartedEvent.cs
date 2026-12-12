using Cortex.Mediator.Notifications;

namespace Repsol.ServiceStations.u202422620.Shared.Application.Events;

public sealed record DispenseStartedEvent(int PumpStationId, Guid DispenseId, DateTime StartedAt) : INotification;
