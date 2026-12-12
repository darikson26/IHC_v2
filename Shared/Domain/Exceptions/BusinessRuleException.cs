namespace Repsol.ServiceStations.u202422620.Shared.Domain.Exceptions;

public sealed class BusinessRuleException : Exception
{
    public BusinessRuleException(string errorCode, int statusCode) : base(errorCode)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    public string ErrorCode { get; }
    public int StatusCode { get; }
}
