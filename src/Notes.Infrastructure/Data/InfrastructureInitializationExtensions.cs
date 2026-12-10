using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Notes.Infrastructure.Data
{
    public static class InfrastructureInitializationExtensions
    {
        public static async Task InitializeInfrastructureAsync(this IServiceProvider services, CancellationToken ct = default)
        {
            if (EF.IsDesignTime)
                return;

            using var scope = services.CreateScope();

            var options = scope.ServiceProvider
                .GetRequiredService<IOptions<DatabaseOptions>>()
                .Value;

            var logger = scope.ServiceProvider
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("Notes.Infrastructure.Database");

            if (!options.AutoMigrate)
            {
                logger.LogInformation(
                    "AutoMigrate выключен. Миграции БД не применяются.");
                return;
            }

            var bd = scope.ServiceProvider.GetRequiredService<NotesServerDBContext>();

            int maxAttempts = Math.Max(1, options.RetryCount + 1);

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    await bd.Database.MigrateAsync(ct);
                    logger.LogInformation("Миграции БД прошли успешно");
                    return;
                }
                catch (NpgsqlException ex) when (ex.IsTransient && attempt < maxAttempts)
                {
                    logger.LogWarning(
                        ex,
                        "БД не готова. Повтор {Attempt}/{RetryCount}",
                        attempt,
                        options.RetryCount);


                    await Task.Delay(TimeSpan.FromSeconds(options.RetryDelaySeconds), ct);
                }
            }
        }
    }
}
