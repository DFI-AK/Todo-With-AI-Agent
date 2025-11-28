using Todo.Application.Common.Interfaces;

namespace Todo.Application.TodoItems.Commands.DeleteTodoItem
{
    public record DeleteTodoItemCommand(Guid ItemId) : IRequest<bool>;

    internal sealed class DeleteTodoItemCommandHandler(ITodoDbContext context) : IRequestHandler<DeleteTodoItemCommand, bool>
    {
        public async Task<bool> Handle(DeleteTodoItemCommand request, CancellationToken cancellationToken)
        {
            var entity = await context.TodoItem.FindAsync([request.ItemId], cancellationToken)
                ?? throw new InvalidOperationException("Entity not founded with this id.");

            context.TodoItem.Remove(entity);

            await context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
