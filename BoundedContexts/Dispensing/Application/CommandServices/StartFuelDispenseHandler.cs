using System.Net;
using Cortex.Mediator;
using Cortex.Mediator.Commands;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Application.ACL;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Application.Commands;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Enums;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Repositories;
using Repsol.ServiceStations.u202422620.Shared.Application;
using Repsol.ServiceStations.u202422620.Shared.Application.Events;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Application.CommandServices;

public sealed class StartFuelDispenseHandler(
    IFuelDispenseEventRepository repository,
    IPumpStationContextFacade pumpStationContextFacade,
    IUnitOfWork unitOfWork,
    IMediator mediator)
    : ICommandHandler<StartFuelDispenseCommand, Result<FuelDispenseEvent>>
{
    public Task<Result<FuelDispenseEvent>> Handle(
        StartFuelDispenseCommand command,
        CancellationToken cancellationToken)
    {
        if (command.VolumeLiters <= 0 || command.UnitPricePerLiter <= 0)
        {
            return Task.FromResult(Result<FuelDispenseEvent>.Failure("InvalidVolumeOrPrice", (int)HttpStatusCode.BadRequest));
        }

        if (command.StartedAt > DateTime.UtcNow)
        {
            return Task.FromResult(Result<FuelDispenseEvent>.Failure("StartedAtInFuture", (int)HttpStatusCode.BadRequest));
        }

        if (!Enum.TryParse<DispenseStatus>(command.DispenseStatus, true, out var dispenseStatus) ||
            !Enum.IsDefined(dispenseStatus) ||
            !dispenseStatus.ToString().Equals(command.DispenseStatus, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(Result<FuelDispenseEvent>.Failure("InvalidDispenseStatus", (int)HttpStatusCode.BadRequest));
        }

        return unitOfWork.ExecuteInTransactionAsync(async transactionToken =>
        {
            var stationState = await pumpStationContextFacade.GetDispenseStateAsync(
                command.PumpStationId,
                transactionToken);

            if (stationState is null)
            {
                return Result<FuelDispenseEvent>.Failure("FuelPumpStationNotFound", (int)HttpStatusCode.NotFound);
            }

            if (!stationState.IsOperational)
            {
                return Result<FuelDispenseEvent>.Failure("CalibrationRequired", (int)HttpStatusCode.BadRequest);
            }

            if (!stationState.CanAcceptDispense)
            {
                return Result<FuelDispenseEvent>.Failure("DispenseAlreadyInProgress", (int)HttpStatusCode.Conflict);
            }

            var dispenseEvent = FuelDispenseEvent.Create(
                command.PumpStationId,
                command.VolumeLiters,
                command.UnitPricePerLiter,
                command.AttendantCode,
                dispenseStatus,
                command.StartedAt);

            await repository.AddAsync(dispenseEvent, transactionToken);
            await unitOfWork.SaveChangesAsync(transactionToken);
            await mediator.PublishAsync(
                new DispenseStartedEvent(dispenseEvent.PumpStationId, dispenseEvent.DispenseId, dispenseEvent.StartedAt),
                transactionToken);

            return Result<FuelDispenseEvent>.Success(dispenseEvent);
        }, cancellationToken);
    }
}
