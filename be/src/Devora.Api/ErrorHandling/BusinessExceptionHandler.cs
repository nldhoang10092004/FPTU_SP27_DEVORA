using Devora.Services.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Devora.Api.ErrorHandling;

/// <summary>Turns a <see cref="BusinessException"/> into ProblemDetails with the error code in "code".</summary>
public class BusinessExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    private const string CodeExtensionName = "code";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not BusinessException businessException)
        {
            return false;
        }

        var statusCode = GetStatusCode(businessException.Type);
        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Detail = businessException.Message
        };
        problemDetails.Extensions[CodeExtensionName] = businessException.Code;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });
    }

    private static int GetStatusCode(BusinessErrorType errorType)
    {
        return errorType switch
        {
            BusinessErrorType.InvalidInput => StatusCodes.Status400BadRequest,
            BusinessErrorType.Unauthenticated => StatusCodes.Status401Unauthorized,
            BusinessErrorType.Forbidden => StatusCodes.Status403Forbidden,
            BusinessErrorType.NotFound => StatusCodes.Status404NotFound,
            BusinessErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => throw new ArgumentOutOfRangeException(nameof(errorType), errorType, "Unknown business error type.")
        };
    }
}
