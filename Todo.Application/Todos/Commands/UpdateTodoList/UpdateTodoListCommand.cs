
using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;

namespace Todo.Application.Todos.Commands.UpdateTodoList
{
    public record UpdateTodoListCommand(Guid ListId, string Title) : IRequest<bool>;

    internal sealed class UpdateTodoListCommandHandler(IDataOperation<TodoList> repository) : IRequestHandler<UpdateTodoListCommand, bool>
    {
        public async Task<bool> Handle(UpdateTodoListCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.Title) || string.IsNullOrEmpty(request.ListId.ToString()))
            {
                throw new ApplicationException("Title or list id is null or empty.");
            }

            return await repository.UpdateAsync(new()
            {
                Title = request.Title,
                Id = request.ListId,
            }, cancellationToken);
        }
    }
}
