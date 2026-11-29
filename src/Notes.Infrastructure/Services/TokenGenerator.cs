using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Notes.Application.Interfaces.Infrastructure;
using Notes.Application.Models;
using Notes.Infrastructure.JWTOptions;

namespace Notes.Infrastructure.Services
{
    public sealed class TokenGenerator : ITokenGenerator
    {
        private const int RefreshTokenBytes = 64;

        private readonly IDateTimeProvider _clock;
        private readonly SigningCredentials _credentials;
        private readonly JwtSecurityTokenHandler _handler = new();
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _accessTokenMinutes;
        private readonly int _refreshTokenDays;

        public TokenGenerator(IOptions<JwtOptions> options, IDateTimeProvider clock)
        {
            _clock = clock;

            var jwt = options.Value;
            var keyBytes = Encoding.UTF8.GetBytes(jwt.Secret);

            _credentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

            _issuer = jwt.Issuer;
            _audience = jwt.Audience;
            _accessTokenMinutes = jwt.AccessTokenMinutes;
            _refreshTokenDays = jwt.RefreshTokenDays;
        }

        public AccessTokenModel GenerateAccessToken(Guid userId)
        {
            var now = _clock.UtcNow;
            var expiresAt = now.AddMinutes(_accessTokenMinutes);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: _credentials);

            return new AccessTokenModel(_handler.WriteToken(token), expiresAt);
        }

        public RefreshTokenIssueModel GenerateRefreshToken()
        {
            var token = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(RefreshTokenBytes));
            var expiresAt = _clock.UtcNow.AddDays(_refreshTokenDays);

            return new RefreshTokenIssueModel(token, expiresAt);
        }
    }
}