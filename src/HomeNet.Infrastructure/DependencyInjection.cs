using HomeNet.Domain.Observations;
using HomeNet.Infrastructure.Collection;
using HomeNet.Infrastructure.Configuration;
using HomeNet.Infrastructure.Panel;
using HomeNet.Infrastructure.Persistence;
using HomeNet.Infrastructure.Scanning;
using HomeNet.Infrastructure.Starlink;
using HomeNet.Infrastructure.Tracking;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HomeNet.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database, data sources and the background collector. Values come from the
    /// environment (.env): POSTGRES_*, STARLINK_ROUTER_ADDRESS, SCAN_SUBNET, SCAN_INTERVAL_SECONDS.
    /// </summary>
    public static IServiceCollection AddHomeNetInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        // A factory, because Blazor Server keeps one scope per browser tab for a long time:
        // every query and command creates its own short-lived context instead.
        services.AddDbContextFactory<HomeNetDbContext>(db => db
            .UseNpgsql(BuildConnectionString(configuration))
            .UseSnakeCaseNamingConvention());
        services.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<HomeNetDbContext>>().CreateDbContext());

        services.AddOptions<HomeNetOptions>().Configure(options =>
        {
            options.StarlinkRouterAddress = configuration["STARLINK_ROUTER_ADDRESS"] ?? options.StarlinkRouterAddress;
            options.ScanSubnet = configuration["SCAN_SUBNET"] ?? options.ScanSubnet;
            if (int.TryParse(configuration["SCAN_INTERVAL_SECONDS"], out var seconds) && seconds >= 15)
            {
                options.ScanInterval = TimeSpan.FromSeconds(seconds);
            }
        });

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IDeviceSource, NetworkScanner>();
        // Not set: default address. Set but empty: no router query (network scan only).
        if (configuration["STARLINK_ROUTER_ADDRESS"] is not { Length: 0 })
        {
            services.AddSingleton<IDeviceSource, StarlinkRouterSource>();
        }

        services.AddScoped<DeviceTracker>();
        services.AddSingleton<CollectionSignal>();
        services.AddSingleton<PanelQueries>();
        services.AddSingleton<PanelCommands>();
        services.AddSingleton<CollectorWorker>();
        services.AddHostedService(sp => sp.GetRequiredService<CollectorWorker>());
        return services;
    }

    private static string BuildConnectionString(IConfiguration configuration)
    {
        string Require(string key) => configuration[key] is { Length: > 0 } value
            ? value
            : throw new InvalidOperationException($"{key} is missing. Copy .env.example to .env and fill it in.");

        return $"Host={configuration["POSTGRES_HOST"] ?? "localhost"};Port={configuration["POSTGRES_PORT"] ?? "5432"};" +
               $"Database={Require("POSTGRES_DB")};Username={Require("POSTGRES_USER")};Password={Require("POSTGRES_PASSWORD")}";
    }
}
