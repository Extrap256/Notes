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

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var traceId = System.Diagnostics.Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;

        context.ProblemDetails.Extensions.TryAdd("traceId", traceId);
    };
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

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
            OnChallenge = async context =>
            {
                if (context.Response.HasStarted)
                    return;

                context.HandleResponse();

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers.WWWAuthenticate = "Bearer";

                await AuthProblems.Write(
                    context.HttpContext,
                    StatusCodes.Status401Unauthorized,
                    "Требуется аутентификация",
                    "Отсутствующий или недействительный токен",
                    "unauthorized");

            },

            OnForbidden = async context =>
            {
                if (context.Response.HasStarted)
                    return;

                context.Response.StatusCode = StatusCodes.Status403Forbidden;

                await AuthProblems.Write(
                    context.HttpContext,
                    StatusCodes.Status403Forbidden,
                    "Доступ запрещен",
                    "Недостаточно прав для выполнения операции",
                    "forbidden");
            }
        };
    });

builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    Console.WriteLine("Текущая среда: Development");
//}

//var dbOptions = app.Services.GetRequiredService<IOptions<DatabaseOptions>>().Value;
//app.Logger.LogInformation("AutoMigrate: {AutoMigrate}", dbOptions.AutoMigrate);

await app.Services.InitializeInfrastructureAsync(app.Lifetime.ApplicationStopping);

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndopints();

app.Run();