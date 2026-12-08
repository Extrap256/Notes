namespace Notes.Api.Contracts.Responses.Auth
{
    public record AuthResponse(string AccessToken, string refreshToken, int ExpiresIn);
}
