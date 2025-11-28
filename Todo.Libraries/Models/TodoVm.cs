using System.ComponentModel;

namespace Todo.Libraries.Models
{
    public record TodoVm
    {
        [property: Description("List of todos.")]
        public IReadOnlyCollection<TodoListDto> Todos { get; init; } = [];

        [property: Description("List of predefined priorities for the application.")]
        public IReadOnlyCollection<Priority> Priorities { get; init; } = [];
    }

    public record Priority
    {
        public int Id { get; init; }
        public string? Label { get; set; }
    }
}
