namespace Repsol.ServiceStations.u202422620.Shared.Domain.Model.Aggregates;

public abstract class AuditableAggregateRoot
{
    public int Id { get; protected set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
}
