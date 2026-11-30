using System.ComponentModel.DataAnnotations;

namespace Notes.Api.Contracts.Requests.Auth
{
    public class RefreshRequest
    {
        [Required]
        public string RefreshToken { get; init; } = string.Empty;
    }
}
