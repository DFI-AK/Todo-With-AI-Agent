using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;
using Todo.Infrastructure.Data;
using Todo.Infrastructure.Repositories;
using Todo.Infrastructure.Services;
using Todo.Libraries.Common;
using Todo.Libraries.Interceptors;

namespace Todo.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructureService(this IHostApplicationBuilder builder, string connectionString)
        {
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
            builder.Services.AddScoped<IDataOperation<TodoList>, TodoListRepository>();
            builder.Services.AddScoped<IKernelAgentProvider, KernelAgentProvider>();
        }
    }
}
