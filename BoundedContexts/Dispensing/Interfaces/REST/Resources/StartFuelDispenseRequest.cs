using System.ComponentModel.DataAnnotations;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Interfaces.REST.Resources;

public sealed class StartFuelDispenseRequest : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int PumpStationId { get; init; }

    public decimal VolumeLiters { get; init; }

    public decimal UnitPricePerLiter { get; init; }

    [Required]
    [StringLength(16, MinimumLength = 1)]
    public string AttendantCode { get; init; } = string.Empty;

    [Required]
    [StringLength(20, MinimumLength = 1)]
    public string DispenseStatus { get; init; } = string.Empty;

    public DateTime StartedAt { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (VolumeLiters <= 0)
        {
            yield return new ValidationResult("VolumeLiters must be greater than 0.", [nameof(VolumeLiters)]);
        }

        if (UnitPricePerLiter <= 0)
        {
            yield return new ValidationResult("UnitPricePerLiter must be greater than 0.", [nameof(UnitPricePerLiter)]);
        }

        if (StartedAt == default)
        {
            yield return new ValidationResult("StartedAt is required.", [nameof(StartedAt)]);
        }
    }
}
