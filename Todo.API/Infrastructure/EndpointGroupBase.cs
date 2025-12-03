namespace Todo.API.Infrastructure
{
    public abstract class EndpointGroupBase
    {
        public virtual string? GroupName { get; private set; }
        public abstract void Map(RouteGroupBuilder groupBuilder);
    }
}
