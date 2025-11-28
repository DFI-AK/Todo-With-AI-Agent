using System.ComponentModel;
using Todo.Libraries.Enums;

namespace Todo.Libraries.Models
{
    public record TodoItemDto
    {
        [property: Description("Id of the todo item.")]
        public string? Id { get; init; }

        [property: Description("Title for the todo item.")]
        [property: DefaultValue("First todo item")]
        public string? Title { get; init; }

        [property: Description("Content about the todo item.")]
        [property: DefaultValue("Content in the todo item, blah blah blah!...")]
        public string? Content { get; init; }

        [property: Description("Shows if the task is completed or not.")]
        public bool Done { get; init; }

        [property: Description("Creation datetime")]
        public DateTimeOffset Created { get; init; }

        [property: Description("Priority enum as string value will be diplay here.")]
        public Enums.Priority? Priority { get; init; }
    }
}
