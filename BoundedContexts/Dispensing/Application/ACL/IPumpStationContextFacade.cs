namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Application.ACL;

public sealed record PumpStationDispenseState(bool IsOperational, bool CanAcceptDispense);

public interface IPumpStationContextFacade
{
    Task<PumpStationDispenseState?> GetDispenseStateAsync(int pumpStationId, CancellationToken cancellationToken);
}
