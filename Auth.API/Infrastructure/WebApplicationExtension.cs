using System.Reflection;

namespace Auth.API.Infrastructure
{
    public static class WebApplicationExtension
    {
        public static WebApplication MapEndpoints(this WebApplication app)
        {
            var endpointType = typeof(EndpointGroupBase);

            var assembly = Assembly.GetExecutingAssembly();

            var endpointTypes = assembly.GetExportedTypes().Where(t => t.IsSubclassOf(endpointType));

            foreach (var type in endpointTypes)
            {
                if (Activator.CreateInstance(type) is EndpointGroupBase instance)
                {
                    var groupName = instance.GroupName ?? instance.GetType().Name;
                    var groupBuilder = app.MapGroup($"/auth/{groupName}").WithTags(groupName);

                    instance.Map(groupBuilder);
                }
            }

            return app;
        }
    }
}
