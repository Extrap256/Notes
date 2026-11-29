namespace Notes.Infrastructure.JWTOptions
{
    public class JwtOptions
    {
        public const string SectionName = "JWT";

        public string Secret { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int AccessTokenMinutes { get; set; }
        public int RefreshTokenDays { get; set; }
    }
}
