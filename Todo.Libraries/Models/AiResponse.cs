using System.ComponentModel;

namespace Todo.Libraries.Models
{
    public record AiResponse
    {
        [Description("Assistant or User Author role.")]
        public string? Sender { get; set; }

        [Description("If there's a plain text response.")]
        public string? TextResponse { get; init; }

        [Description("Todo list")]
        public IReadOnlyCollection<TodoListDto> Todos { get; init; } = [];

        [Description("Suggested operations, which uses the Plugin Functions.")]
        public IReadOnlyCollection<string> SuggestedOperations { get; init; } = [];
    }
}
