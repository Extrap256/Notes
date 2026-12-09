using Notes.Api.Contracts.Errors;

namespace Notes.Api.Extensions
{
    public static class ErrorResults
    {
        public static IResult Validation(
            string message,
            IEnumerable<ValidationErrorDetail>? details = null)
            => Json(
                ErrorCodes.ValidationError,
                StatusCodes.Status400BadRequest,
                message,
                details?.ToArray() ?? []);

        public static IResult Unauthorized(string message)
            => Json(ErrorCodes.Unauthorized, StatusCodes.Status401Unauthorized, message, null);

        public static IResult Forbidden(string message)
            => Json(ErrorCodes.Forbidden, StatusCodes.Status403Forbidden, message, null);

        public static IResult NotFound(string message)
            => Json(ErrorCodes.NotFound, StatusCodes.Status404NotFound, message, null);

        public static IResult Conflict(string message)
            => Json(ErrorCodes.Conflict, StatusCodes.Status409Conflict, message, null);

        public static IResult Internal(string message)
            => Json(ErrorCodes.InternalError, StatusCodes.Status500InternalServerError, message, null);


        private static IResult Json(
            string error,
            int statusCode,
            string message,
            ValidationErrorDetail[]? details)
            => Results.Json(
                new ErrorResponse(statusCode, error, message, details),
                statusCode: statusCode);
    }
}
