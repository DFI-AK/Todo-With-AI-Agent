using Auth.Domain.Constants;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Auth.Infrastructure.Data
{
    public static class AuthDbContextInitializerExtension
    {
        public static async ValueTask AddSeedAsync(this IApplicationBuilder builder)
        {
            var scope = builder.ApplicationServices.CreateScope();
            var provider = scope.ServiceProvider;
            var initializer = provider.GetRequiredService<SeedingService>();
            var environment = provider.GetRequiredService<IHostEnvironment>();

            await initializer.AddMigrationAsync(environment.IsDevelopment());
        }
    }

    internal sealed class SeedingService(ILogger<SeedingService> logger, AuthDbContext context, RoleManager<ApplicationRole> roleManager)
    {
        private readonly ILogger<SeedingService> _logger = logger;
        private readonly AuthDbContext _context = context;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

        public async ValueTask AddMigrationAsync(bool isDevelopment)
        {
            try
            {
                if (isDevelopment)
                {
                    await _context.Database.EnsureDeletedAsync();
                    await _context.Database.EnsureCreatedAsync();
                }
                else if (!isDevelopment && _context.Database.IsNpgsql())
                {
                    await _context.Database.MigrateAsync();
                }
                await SeedRolesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occured, during the migration process.");
                throw;
            }
        }

        async ValueTask SeedRolesAsync()
        {
            var roles = Enum.GetValues<Roles>()
                .Select(x => x.ToString());

            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new(role));
                }
            }
        }
    }
}
