namespace Repsol.ServiceStations.u202422620.Shared.Interfaces.REST.Resources;

public static class ApiMessageCatalog
{
    public static string GetMessage(string errorCode, string culture)
    {
        var isSpanish = culture.StartsWith("es", StringComparison.OrdinalIgnoreCase);
        var isPeruvian = culture.Equals("es-PE", StringComparison.OrdinalIgnoreCase);

        return (errorCode, isSpanish, isPeruvian) switch
        {
            ("FuelPumpStationNotFound", true, _) => "No se encontró el surtidor de combustible.",
            ("CalibrationRequired", true, _) => "El surtidor de combustible requiere calibración.",
            ("DispenseAlreadyInProgress", true, true) => "El surtidor ya tiene un despacho en curso.",
            ("DispenseAlreadyInProgress", true, false) => "El surtidor ya tiene un repostaje en curso.",
            ("InvalidDispenseStatus", true, _) => "El estado del despacho no es válido.",
            ("InvalidVolumeOrPrice", true, _) => "El volumen y el precio por litro deben ser mayores que cero.",
            ("StartedAtInFuture", true, _) => "La fecha de inicio no puede ser futura.",
            ("ValidationFailed", true, _) => "La solicitud contiene errores de validación.",
            ("UnexpectedError", true, _) => "Ocurrió un error inesperado.",
            ("FuelPumpStationNotFound", false, _) => "Fuel pump station was not found.",
            ("CalibrationRequired", false, _) => "Fuel pump station requires calibration",
            ("DispenseAlreadyInProgress", false, _) => "A dispense is already in progress for this fuel pump station.",
            ("InvalidDispenseStatus", false, _) => "Dispense status is not valid.",
            ("InvalidVolumeOrPrice", false, _) => "Volume and unit price per liter must be greater than zero.",
            ("StartedAtInFuture", false, _) => "StartedAt cannot be in the future.",
            ("ValidationFailed", false, _) => "The request contains validation errors.",
            _ => "An unexpected error occurred."
        };
    }
}
