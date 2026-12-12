using System.Net;

namespace Repsol.ServiceStations.u202422620.Shared.Application;

public sealed record Result<T>(bool IsSuccess, T? Value, string? ErrorCode, int StatusCode)
{
    public static Result<T> Success(T value) => new(true, value, null, (int)HttpStatusCode.OK);
    public static Result<T> Failure(string errorCode, int statusCode) => new(false, default, errorCode, statusCode);
}
