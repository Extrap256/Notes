using System.ComponentModel.DataAnnotations;

namespace Notes.Api.Contracts.Requests.Auth
{
    public class RegisterRequest
    {
        [Required]
        [MinLength(3)]
        [RegularExpression(@"^\S+$", ErrorMessage = "Логин не должен содежать пробелы")]
        public string Login { get; init; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password {  get; init; } = string.Empty;
    }
}
