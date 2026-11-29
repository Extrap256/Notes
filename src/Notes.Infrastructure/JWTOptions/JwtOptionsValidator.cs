using System.Text;
using Microsoft.Extensions.Options;

namespace Notes.Infrastructure.JWTOptions
{
    public class JwtOptionsValidator : IValidateOptions<JwtOptions>
    {
        public ValidateOptionsResult Validate(string? name, JwtOptions options)
        {
            var failures = new List<string>();

            if (string.IsNullOrWhiteSpace(options.Secret))
                failures.Add("Jwt:Secret обязателен");
            else if (Encoding.UTF8.GetByteCount(options.Secret) < 32)
                failures.Add("Jwt:Secret должен быть 32 байта");

            if (string.IsNullOrWhiteSpace(options.Issuer))
                failures.Add("Jwt:Issuer обязателен");
            if (string.IsNullOrWhiteSpace(options.Audience))
                failures.Add("Jwt:Audience обязателен");
            if (options.AccessTokenMinutes is < 1 or > 120)
                failures.Add("Jwt:AccessTokenMinutes должен быть от 1 до 120");
            if (options.RefreshTokenDays is < 1 or > 90)
                failures.Add("Jwt:RefreshTokenDays должен быть от 1 до 90");

            return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
        }
    }
}
