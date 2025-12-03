namespace Todo.Libraries.Common
{
    public interface IUser
    {
        public string? Id { get; }
        public string[] Roles { get; }
    }
}
