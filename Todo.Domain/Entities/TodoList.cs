
namespace Todo.Domain.Entities
{
    public class TodoList : BaseAuditableEntity
    {
        public string? Title { get; set; }
        public ICollection<TodoItem> TodoItems { get; set; } = [];
    }
}
