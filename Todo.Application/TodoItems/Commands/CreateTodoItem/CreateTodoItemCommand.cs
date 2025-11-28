using System.ComponentModel;
using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;
using Todo.Libraries.Models;

namespace Todo.Application.TodoItems.Commands.CreateTodoItem
{
    public record CreateTodoItemCommand(
        [property: Description("Todo list id")] Guid ListId,
        [property: Description("Todo item's title")] string Title,
        [property: Description("Content about the todo item.")] string Content,
        [property: Description("Prioritize the todo items")] Libraries.Enums.Priority Priority) : IRequest<TodoItemDto>;

    internal sealed class CreateTodoItemCommandHandler(ITodoDbContext context, IMapper mapper) : IRequestHandler<CreateTodoItemCommand, TodoItemDto>
    {
        public async Task<TodoItemDto> Handle(CreateTodoItemCommand request, CancellationToken cancellationToken)
        {
            var entity = new TodoItem()
            {
                Title = request.Title,
                Content = request.Content,
                Priority = request.Priority,
                ListId = request.ListId
            };

            await context.TodoItem.AddAsync(entity, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return mapper.Map<TodoItemDto>(entity);
        }
    }
}
