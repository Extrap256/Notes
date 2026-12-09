namespace Notes.Api.Contracts.Errors
{
    public record ValidationErrorDetail(
        string Field,
        string Message);
}
