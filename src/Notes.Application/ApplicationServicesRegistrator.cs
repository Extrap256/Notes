using Microsoft.Extensions.DependencyInjection;
using Notes.Application.Interfaces.Application;
using Notes.Application.Services;

namespace Notes.Application
{
    public static class ApplicationServicesRegistrator
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<INoteSyncService, NoteSyncService>();
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}
