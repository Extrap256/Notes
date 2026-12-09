using Notes.Api.Contracts.Responses.Auth;
using Notes.Api.Extensions;
using Notes.Api.Filters;
using Notes.Application.Interfaces.Application;
using Notes.Application.Interfaces.Infrastructure;
using Notes.Application.Models;

namespace Notes.Api.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndopoints(this IEndpointRouteBuilder app)
        {
            var auth = app.MapGroup("/api/auth")
                .AllowAnonymous();

            auth.MapPost("/register", Register)
                .AddEndpointFilter<ValidationEndpointFilter<Contracts.Requests.Auth.RegisterRequest>>()
                .WithMetadata(new ValidationMessageAttribute("Не удалось создать пользователя"));

            auth.MapPost("/login", Login)
                .AddEndpointFilter<ValidationEndpointFilter<Contracts.Requests.Auth.LoginRequest>>()
                .WithMetadata(new ValidationMessageAttribute("Не удалось войти"));

            auth.MapPost("/refresh", Refresh)
                .AddEndpointFilter<ValidationEndpointFilter<Contracts.Requests.Auth.RefreshRequest>>()
                .WithMetadata(new ValidationMessageAttribute("Не удалось обновить токен"));
        }


        private static async Task<IResult> Register(
            Contracts.Requests.Auth.RegisterRequest request,
            IAuthService authService,
            HttpContext context,
            CancellationToken ct)
        {
            var result = await authService.RegisterAsync(request.Login, request.Password, ct);

            if (!result.IsSuccess)
                return ErrorResults.Conflict("Пользователь с таким логином уже существует");

            var response = new RegisterResponse(result.UserId!.Value, request.Login);

            return Results.Json(response, statusCode: StatusCodes.Status201Created);
        }


        private static async Task<IResult> Login(
            Contracts.Requests.Auth.LoginRequest request,
            IAuthService authService,
            IDateTimeProvider dateTimeProvider,
            HttpContext context,
            CancellationToken ct)
        {
            var result = await authService.LoginAsync(request.Login, request.Password, ct);

            if (!result.IsSuccess)
                return ErrorResults.Unauthorized("Неверный логин или пароль");

            return Results.Ok(ToAuthTokensResponse(result.Tokens!, dateTimeProvider));
        }

        private static AuthResponse ToAuthTokensResponse(AuthPairTokenModel model, IDateTimeProvider dateTimeProvider) =>
            new(
                model.AccessToken,
                model.RefreshToken,
                (int)(model.AccessTokenExpiresAt - dateTimeProvider.UtcNow).TotalSeconds);

        private static async Task<IResult> Refresh(
            Contracts.Requests.Auth.RefreshRequest request,
            ITokenService tokenService,
            IDateTimeProvider dateTimeProvider,
            HttpContext context,
            CancellationToken ct)
        {
            var result = await tokenService.RefreshAsync(request.RefreshToken, ct);

            if (result == null)
                return ErrorResults.Unauthorized("refresh токен недействителен или истек");

            return Results.Ok(ToAuthTokensResponse(result, dateTimeProvider));
        }
    }
}
