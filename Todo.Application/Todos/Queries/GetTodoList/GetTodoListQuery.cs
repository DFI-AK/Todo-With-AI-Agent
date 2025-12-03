using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;
using Todo.Libraries.Models;

namespace Todo.Application.Todos.Queries.GetTodoList
{
    public record GetTodoListQuery : IRequest<List<TodoListDto>>;

    internal sealed class GetTodoListQueryHandler(IDataOperation<TodoList> repository, IMapper mapper) : IRequestHandler<GetTodoListQuery, List<TodoListDto>>
    {
        public async Task<List<TodoListDto>> Handle(GetTodoListQuery request, CancellationToken cancellationToken)
        {
            var entities = await repository.ReadAllAsync(cancellation: cancellationToken);
            return mapper.Map<List<TodoListDto>>(entities);
        }
    }
}
