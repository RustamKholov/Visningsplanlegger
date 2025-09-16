using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ViewingPlanner.Data.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddViewingPlannerData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=viewingplanner.db";

        services.AddDbContext<ViewingPlannerDbContext>(options =>
        {
            options.UseSqlite(connectionString);

            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        });

        return services;
    }

    public static async Task EnsureDatabaseCreatedAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ViewingPlannerDbContext>();
        await context.Database.EnsureCreatedAsync();
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ViewingPlannerDbContext>();
        await context.Database.MigrateAsync();
    }
}
