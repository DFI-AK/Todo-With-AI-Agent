using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Auth.Infrastructure.Data
{
    public sealed class AuthDbContext(DbContextOptions<AuthDbContext> options)
        : IdentityDbContext<ApplicationUser, ApplicationRole, Guid,
            IdentityUserClaim<Guid>, ApplicationUserRole, IdentityUserLogin<Guid>,
            IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>(options)
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            builder.Entity<ApplicationUserRole>(x => x.ToTable("UserRoles"));
            builder.Entity<IdentityUserClaim<Guid>>(x => x.ToTable("UserClaims"));
            builder.Entity<IdentityUserLogin<Guid>>(x => x.ToTable("UserLogins"));
            builder.Entity<IdentityRoleClaim<Guid>>(x => x.ToTable("RoleClaims"));
            builder.Entity<IdentityUserToken<Guid>>(x => x.ToTable("UserTokens"));
        }
    }
}
