using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Notes.Api.Endpoints;
using Notes.Api.ExceptionHandling;
using Notes.Api.Extensions;
using Notes.Application;
using Notes.Infrastructure;
using Notes.Infrastructure.Data;
using Notes.Infrastructure.JWTOptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>, IHostEnvironment>((options, jwtOptions, env) =>
    {
        var jwt = jwtOptions.Value;

        options.RequireHttpsMetadata = !env.IsDevelopment();
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,

            ValidateAudience = true,
            ValidAudience = jwt.Audience,

            ValidateLifetime = true,
            RequireExpirationTime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),

            ValidAlgorithms = new[]
            {
                SecurityAlgorithms.HmacSha256
            },

            ClockSkew = TimeSpan.Zero,

            NameClaimType = "sub",
            RoleClaimType = "role"
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("JwtBearer");

                logger.LogWarning(
                    context.Exception,
                    "JWT authentication failed");

                return Task.CompletedTask;
            },

            OnChallenge = async context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("JwtBearer");

                logger.LogWarning(
                    "JWT challenge. AuthenticateFailure: {FailureType} {FailureMessage}",
                    context.AuthenticateFailure?.GetType().Name,
                    context.AuthenticateFailure?.Message);

                if (context.Response.HasStarted)
                    return;

                context.HandleResponse();
                context.Response.Headers.WWWAuthenticate = "Bearer";

                await ErrorResults.Unauthorized("Отсутствующий или недействительный токен")
                    .ExecuteAsync(context.HttpContext);
            },

            OnForbidden = async context =>
            {
                if (context.Response.HasStarted)
                    return;

                await ErrorResults.Forbidden(
                    "Недостаточно прав для выполнения команды")
                    .ExecuteAsync(context.HttpContext);
            }
        };
    });

builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

var corsOriginsRaw = builder.Configuration["Cors:AllowedOrigins"] ?? string.Empty;

var corsOrigins = corsOriginsRaw
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(origin => origin.TrimEnd('/'))
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();

foreach (var origin in corsOrigins)
{
    if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) ||
        (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
        uri.AbsolutePath != "/" ||
        !string.IsNullOrEmpty(uri.Query))
    {
        throw new InvalidOperationException(
            $"Некорректный CORS origin: '{origin}'. Ожидаётся формат http(s)://host(:port).");
    }
}

var corsEnabled = corsOrigins.Length > 0;

if (corsEnabled)
{
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy
                .WithOrigins(corsOrigins)
                .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                .WithHeaders("Content-Type", "Authorization")
                .WithExposedHeaders("Location")
                .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
        });
    });
}

var app = builder.Build();

await app.Services.InitializeInfrastructureAsync(app.Lifetime.ApplicationStopping);

app.UseExceptionHandler();

app.MapGet("/health/live", () => Results.Ok(new { status = "live" }))
    .AllowAnonymous();

app.UseStatusCodePages(async context =>
{
    var http = context.HttpContext;

    if (http.Response.HasStarted)
        return;

    var status = http.Response.StatusCode;

    if (status < 400)
        return;

    var result = status switch
    {
        400 => ErrorResults.Validation("Некорректный запрос"),
        401 => ErrorResults.Unauthorized("Требуется аутентификация"),
        403 => ErrorResults.Forbidden("Доступ запрещён"),
        404 => ErrorResults.NotFound("Ресурс не найден"),
        409 => ErrorResults.Conflict("Конфликт запроса"),
        _ => ErrorResults.Internal("Произошла непредвиденная ошибка")
    };

    await result.ExecuteAsync(http);
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi()
        .AllowAnonymous();
}

// Логирование запросов и ответов
app.Use(async (context, next) =>
{
    var logger = context.RequestServices
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("RequestDiag");

    var hasAuth = context.Request.Headers.ContainsKey("Authorization");

    logger.LogInformation(
        "Incoming {Method} {Path}. Authorization present: {HasAuth}",
        context.Request.Method,
        context.Request.Path,
        hasAuth);

    await next();

    logger.LogInformation(
        "Response {StatusCode} for {Method} {Path}",
        context.Response.StatusCode,
        context.Request.Method,
        context.Request.Path);
});

if (corsEnabled)
{
    app.UseCors();
}
else
{
    app.Logger.LogWarning(
        "CORS не настроен: Cors__AllowedOrigins пуст. Браузерные клиенты будут заблокированы.");
}


app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndopoints();
app.MapNotesEndpoints();

app.Run();