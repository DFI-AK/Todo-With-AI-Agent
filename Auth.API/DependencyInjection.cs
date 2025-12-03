using Auth.API.Infrastructure;
using Todo.Libraries.Common;

namespace Auth.API
{
    public static class DependencyInjection
    {
        public static void AddWebService(this IHostApplicationBuilder builder)
        {
            builder.Services.AddOpenApi();

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddProblemDetails();

            builder.Services.AddExceptionHandler<CustomExceptionHandler>();

            builder.Services.AddScoped<IUser, CurrentUser>();

            builder.Services.AddCors(o => o.AddPolicy("AllowedAccess", p => p.WithOrigins(["http://localhost:4200"]).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
        }
    }
}
