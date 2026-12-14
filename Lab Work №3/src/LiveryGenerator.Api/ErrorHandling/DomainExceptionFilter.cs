using LiveryGenerator.Domain.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace LiveryGenerator.Api.ErrorHandling;

/// <summary>
/// Превращает любую ошибку предметной области в ответ ProblemDetails (RFC 9457).
/// Одно место на всё API: в контроллерах нет try/catch, а HTTP-статус выбирается по виду ошибки.
/// Остальные исключения фильтр пропускает: это сбой, на него ответит UseExceptionHandler кодом 500.
/// </summary>
public sealed class DomainExceptionFilter(ProblemDetailsFactory problemDetailsFactory) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not DomainException error)
            return;

        var status = error.Kind switch
        {
            ErrorKind.Validation => StatusCodes.Status400BadRequest,
            ErrorKind.NotFound => StatusCodes.Status404NotFound,
            ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
            ErrorKind.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest,
        };

        var problem = problemDetailsFactory.CreateProblemDetails(context.HttpContext, status, title: error.Message);
        problem.Extensions["code"] = error.Code;

        context.Result = new ObjectResult(problem) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}
