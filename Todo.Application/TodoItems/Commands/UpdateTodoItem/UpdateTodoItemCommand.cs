using Todo.Application.Common.Interfaces;
using Todo.Libraries.Models;

namespace Todo.Application.TodoItems.Commands.UpdateTodoItem
{
    public record UpdateTodoItemCommand : TodoItemDto, IRequest<bool>;

    internal sealed class UpdateTodoItemCommandHandler(ITodoDbContext context) : IRequestHandler<UpdateTodoItemCommand, bool>
    {
        public async Task<bool> Handle(UpdateTodoItemCommand request, CancellationToken cancellationToken)
        {
            var entity = await context.TodoItem.FindAsync([request.Id], cancellationToken)
                ?? throw new InvalidOperationException("Entity with this id not found.");

            entity.Title = request.Title;
            entity.Content = request.Content;
            entity.IsCompleted = request.Done;

            context.TodoItem.Update(entity);

            await context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
