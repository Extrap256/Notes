using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notes.Api.Extensions;
using Notes.Domain;

namespace Notes.Api.ExceptionHandling
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger = logger;

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is OperationCanceledException
                && httpContext.RequestAborted.IsCancellationRequested)
            {
                _logger.LogDebug(
                    "Запрос был остановлен пользователем. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);
                return true;
            }


            if (httpContext.Response.HasStarted)
                return false;

            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

            IResult result;

            switch (exception)
            {
                case DomainException:
                    _logger.LogInformation(
                        "Ошибка валидации доменной сущности. TraceId: {TraceId}",
                        traceId);
                    result = ErrorResults.Validation(exception.Message);
                    break;

                case BadHttpRequestException:
                case JsonException:
                    _logger.LogInformation(
                        "Ошибка валидации запроса. TraceId: {TraceId}",
                        traceId);

                    result = ErrorResults.Validation("Некорректный запрос");
                    break;

                case UnauthorizedAccessException:
                    _logger.LogWarning(
                        "Ошибка аутентификации. TraceId: {TraceId}",
                        traceId);

                    result = ErrorResults.Unauthorized("Требуется аутентификация");
                    break;

                case DbUpdateConcurrencyException:
                    _logger.LogWarning(
                        "Конфликт в бд. TraceId: {TraceId}",
                        traceId);

                    result = ErrorResults.Conflict(
                        "Данные были изменены другим запросом");
                    break;

                default:
                    _logger.LogError(
                        exception,
                        "Непредвиденная ошибка. TraceId: {TraceId}",
                        traceId);

                    result = ErrorResults.Internal(
                        "Произошла непредвиденная ошибка");
                    break;
            }

            await result.ExecuteAsync(httpContext);

            return true;
        }
    }
}
