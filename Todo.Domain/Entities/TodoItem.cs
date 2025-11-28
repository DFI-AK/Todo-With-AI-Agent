namespace Todo.Domain.Entities
{
    public class TodoItem : BaseAuditableEntity
    {
        public Guid ListId { get; set; }
        public TodoList List { get; init; } = null!;
        public string? Title { get; set; }
        public string? Content { get; set; }
        public bool IsCompleted { get; set; }
        public Priority Priority { get; set; }
    }
}
