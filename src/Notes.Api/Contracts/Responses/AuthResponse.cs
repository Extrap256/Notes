namespace Notes.Api.Contracts.Responses
{
    public record AuthResponse(string AccessToken, string refreshToken, int ExpiresIn);
}
