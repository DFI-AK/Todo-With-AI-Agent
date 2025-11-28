
using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;

namespace Todo.Application.Todos.Commands.DeleteTodoList
{
    public record DeleteTodoListCommand(Guid ListId) : IRequest<bool>;

    internal sealed class DeleteTodoListCommandHandler(IDataOperation<TodoList> repository) : IRequestHandler<DeleteTodoListCommand, bool>
    {
        public async Task<bool> Handle(DeleteTodoListCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.ListId.ToString())) throw new ApplicationException("List id is null or empty.");
            return await repository.DeleteAsync(request.ListId, cancellationToken);
        }
    }
}
