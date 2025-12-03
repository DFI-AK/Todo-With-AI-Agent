namespace Todo.Libraries.Models
{
    public record TodoListDto
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public IReadOnlyCollection<TodoItemDto> Items { get; init; } = [];
    }
}
