using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;
using Todo.Libraries.Models;

namespace Todo.Application.Todos.Commands.CreateTodoList
{
    public record CreateTodoListCommand(string Title) : IRequest<TodoListDto>;

    internal sealed class CreateTodoListCommandHandler(IDataOperation<TodoList> repository, IMapper mapper) : IRequestHandler<CreateTodoListCommand, TodoListDto>
    {
        public async Task<TodoListDto> Handle(CreateTodoListCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.Title)) throw new ApplicationException("Title is null or empty.");

            var entity = await repository.CreateAsync(new() { Title = request.Title }, cancellationToken);

            return mapper.Map<TodoListDto>(entity);
        }
    }
}
