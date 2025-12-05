using Auth.Application.Common.Interfaces;
using Auth.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Todo.Libraries.Models;

namespace Auth.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructureService(this IHostApplicationBuilder builder, string connectionString)
        {
            var jwtSettings = builder.Configuration.GetSection("JWT");

            builder.Services.Configure<TokenModel>(o =>
            {
                o.Issuer = jwtSettings["Issuer"];
                o.DurationInMinutes = int.Parse(jwtSettings["DurationInMinutes"] ?? "20");
                o.Authority = jwtSettings["Authority"];
                o.Audience = jwtSettings["Audience"];
                o.SecretKey = jwtSettings["SecretKey"];
            });

            builder.Services.AddDbContext<AuthDbContext>((sp, o) =>
            {
                o.UseNpgsql(connectionString);
                o.ConfigureWarnings(warning => warning.Ignore(RelationalEventId.PendingModelChangesWarning));
            });

            builder.Services.AddIdentityCore<ApplicationUser>(o =>
            {
                o.SignIn.RequireConfirmedEmail = true;
                o.Password.RequiredLength = 8;
            })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<AuthDbContext>()
                .AddApiEndpoints();

            builder.Services.AddAuthentication()
                .AddJwtBearer(o =>
                {
                    o.SaveToken = true;
                    o.Authority = jwtSettings["Authority"];
                    o.RequireHttpsMetadata = false;
                    o.TokenValidationParameters = new()
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings["Issuer"],
                        ValidAudience = jwtSettings["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]
                        ?? throw new InvalidOperationException("No secret key found.")))
                    };
                });

            builder.Services.AddAuthorization();

            builder.Services.AddScoped<SeedingService>();

            builder.Services.AddTransient<ITokenService, TokenService>();
            builder.Services.AddScoped<IIdentityService, IdentityService>();

        }
    }
}
