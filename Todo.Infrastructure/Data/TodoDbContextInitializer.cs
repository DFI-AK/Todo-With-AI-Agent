using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Todo.Infrastructure.Data
{
    public static class TodoDbContextInitializer
    {
        public static async ValueTask AddSeedAsync(this IApplicationBuilder app)
        {
            var scope = app.ApplicationServices.CreateScope();
            var serviceProvider = scope.ServiceProvider;
            var initializer = serviceProvider.GetRequiredService<SeedingService>();
            var environment = serviceProvider.GetRequiredService<IHostEnvironment>();

            await initializer.AddMigrationAsync(environment.IsDevelopment());
        }
    }

    internal sealed class SeedingService(ILogger<SeedingService> logger, TodoDbContext context)
    {
        private readonly ILogger<SeedingService> _logger = logger;
        private readonly TodoDbContext _context = context;

        public async ValueTask AddMigrationAsync(bool isDevelopment)
        {
            try
            {
                if (isDevelopment)
                {
                    if (_context.Database.IsNpgsql())
                    {
                        await _context.Database.EnsureDeletedAsync();
                        await _context.Database.EnsureCreatedAsync();
                    }
                }
                else
                {
                    if (_context.Database.IsNpgsql())
                    {
                        await _context.Database.MigrateAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occured during the migration");
                throw;
            }
        }
    }
}
