using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace Todo.Application
{
    public static class DependencyInjection
    {
        public static void AddApplicationService(this IHostApplicationBuilder builder)
        {
            builder.Services.AddMediatR(o => o.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
            builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
        }
    }
}
