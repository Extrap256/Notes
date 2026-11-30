using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Notes.Application.Interfaces.Infrastructure;
using Notes.Infrastructure.Data;
using Notes.Infrastructure.Exceptions;
using Notes.Infrastructure.JWTOptions;
using Notes.Infrastructure.Services;

namespace Notes.Infrastructure
{
    public static class InfrastructureServicesRegistrator
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Default");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ConfigurationException("ConnectionString:Default не задан");

            services.AddOptions<JwtOptions>()
                .Bind(configuration.GetSection(JwtOptions.SectionName))
                .ValidateOnStart();

            services.AddOptions<DatabaseOptions>()
                .Bind(configuration.GetSection(DatabaseOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();

            services.AddDbContext<NotesServerDBContext>(options => options.UseNpgsql(connectionString));

            services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<ITokenHasher, TokenHasher>();
            services.AddSingleton<ITokenGenerator, TokenGenerator>();

            services.AddScoped<INoteStorage, NoteStorage>();
            services.AddScoped<ITokenStorage, TokenStorage>();
            services.AddScoped<IUserStorage, UserStorage>();

            return services;
        }
    }
}
