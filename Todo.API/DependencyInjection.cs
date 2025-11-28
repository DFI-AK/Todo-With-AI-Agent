using Todo.API.Infrastructure;

namespace Todo.API
{
    public static class DependencyInjection
    {
        public static void AddWebService(this IHostApplicationBuilder builder)
        {
            builder.Services.AddOpenApi();

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddProblemDetails();

            builder.Services.AddExceptionHandler<CustomExceptionHandler>();
        }
    }
}
