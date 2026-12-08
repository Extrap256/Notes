namespace Notes.Api.Contracts.Errors
{
    public record ErrorResponse(
        int StatusCode,
        string Error,
        string Message,
        ValidationErrorDetail[]? Details);
}
