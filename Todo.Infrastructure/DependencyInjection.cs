using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Todo.Infrastructure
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

            builder.Services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();

            builder.Services.AddDbContext<TodoDbContext>((sp, o) =>
            {
                o.AddInterceptors(sp.GetRequiredService<ISaveChangesInterceptor>());
                o.UseNpgsql(connectionString);
                o.ConfigureWarnings(warning => warning.Ignore(RelationalEventId.PendingModelChangesWarning));
            });

            builder.Services.AddScoped<ITodoDbContext>(sp => sp.GetRequiredService<TodoDbContext>());
            builder.Services.AddScoped<SeedingService>();
            builder.Services.AddScoped<TodoListRepository>();
            builder.Services.AddScoped<TodoItemRepository>();
            builder.Services.AddScoped<IDataOperation<TodoList>, TodoListRepository>();
            builder.Services.AddScoped<IDataOperation<TodoItem>, TodoItemRepository>();
            builder.Services.AddScoped<IKernelAgentProvider, KernelAgentProvider>();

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
        }
    }
}
