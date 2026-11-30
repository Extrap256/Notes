using System.ComponentModel.DataAnnotations;

namespace Notes.Api.Contracts.Requests.Auth
{
    public class LoginRequest
    {
        [Required]
        public string Login { get; init; } = string.Empty;
        [Required]
        public string Password { get; init; } = string.Empty;
    }
}
