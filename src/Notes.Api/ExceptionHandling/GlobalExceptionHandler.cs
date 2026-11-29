using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notes.Domain;
using Notes.Infrastructure.Exceptions;

namespace Notes.Api.ExceptionHandling
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService = problemDetailsService;
        private readonly ILogger<GlobalExceptionHandler> _logger = logger;

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                _logger.LogDebug("Запрос был остановлен пользователем. TraceId: {TraceId}", httpContext.TraceIdentifier);
            }

            if (httpContext.Response.HasStarted)
                return false;

            var (status, title, details, errorCode) = exception switch
            {
                DomainException => (
                StatusCodes.Status400BadRequest,
                "Ошибка валидации",
                exception.Message,
                "domain_validation"),

                UnauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                "Требуется аутентификация",
                "Требуется аутентификация.",
                "unauthorized"),

                DbUpdateConcurrencyException => (
                StatusCodes.Status409Conflict,
                "Конфликт версий",
                "Данные были изменены другим запросом.",
                "version_conflict"),

                BadHttpRequestException => (
                StatusCodes.Status400BadRequest,
                "Некорректный запрос",
                "Запрос не может быть обработан.",
                "bad_request"),

                _ => (
                StatusCodes.Status500InternalServerError,
                "Внутренняя ошибка сервера",
                "Произошла непредвиденная ошибка",
                "internal_error")
            };

            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

            if (status >= 500)
            {
                _logger.LogError(
                    exception,
                    "Необработанная ошибка. TraceId {TraceId}",
                    traceId);
            }
            else if (status is 401 or 409)
            {
                _logger.LogWarning(
                    "Поймана {ExceptionType} как {statusCode}. TraceId: {TraceId}",
                    exception.GetType().Name,
                    status,
                    traceId);
            }
            else
            {
                _logger.LogInformation(
                    "Поймана {ExceptionType} как {statusCode}. TraceId: {TraceId}",
                    exception.GetType().Name,
                    status,
                    traceId);
            }

            httpContext.Response.StatusCode = status;

            var problemDitails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = details,
                Instance = httpContext.Request.Path
            };

            problemDitails.Extensions["traceId"] = traceId;
            problemDitails.Extensions["errorCode"] = errorCode;

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDitails,
                Exception = exception,
            });
        }
    }
}
