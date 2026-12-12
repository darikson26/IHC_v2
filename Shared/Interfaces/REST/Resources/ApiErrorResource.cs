namespace Repsol.ServiceStations.u202422620.Shared.Interfaces.REST.Resources;

public sealed record ApiErrorResource(
    int StatusCode,
    string Message,
    IReadOnlyDictionary<string, string[]>? Errors = null);
