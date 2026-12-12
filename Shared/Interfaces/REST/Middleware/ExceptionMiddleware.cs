using System.Globalization;
using Repsol.ServiceStations.u202422620.Shared.Domain.Exceptions;
using Repsol.ServiceStations.u202422620.Shared.Interfaces.REST.Resources;

namespace Repsol.ServiceStations.u202422620.Shared.Interfaces.REST.Middleware;

public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Request failed.");
            await WriteErrorAsync(context, exception);
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, Exception exception)
    {
        var culture = CultureInfo.CurrentUICulture.Name;
        var statusCode = exception is BusinessRuleException businessRuleException
            ? businessRuleException.StatusCode
            : StatusCodes.Status500InternalServerError;
        var errorCode = exception is BusinessRuleException ruleException
            ? ruleException.ErrorCode
            : "UnexpectedError";
        var message = ApiMessageCatalog.GetMessage(errorCode, culture);

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(
            new ApiErrorResource(statusCode, message),
            cancellationToken: context.RequestAborted);
    }

}
