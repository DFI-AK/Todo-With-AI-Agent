using System.Diagnostics.CodeAnalysis;
using Todo.API.Infrastructure;

namespace Todo.API.Infrastructure
{
    public static class EndpointBuilderExtension
    {
        public static RouteHandlerBuilder MapGet(this IEndpointRouteBuilder builder, Delegate handler, [StringSyntax("Route")] string pattern)
            => builder.MapGet(pattern, handler)
            .WithName(handler.Method.Name);

        public static RouteHandlerBuilder MapPost(this IEndpointRouteBuilder builder, Delegate handler, [StringSyntax("Route")] string pattern)
            => builder.MapPost(pattern, handler)
            .WithName(handler.Method.Name);

        public static RouteHandlerBuilder MapPut(this IEndpointRouteBuilder builder, Delegate handler, [StringSyntax("Route")] string pattern)
            => builder.MapPut(pattern, handler)
            .WithName(handler.Method.Name);

        public static RouteHandlerBuilder MapDelete(this IEndpointRouteBuilder builder, Delegate handler, [StringSyntax("Route")] string pattern)
            => builder.MapDelete(pattern, handler)
            .WithName(handler.Method.Name);
    }
}
