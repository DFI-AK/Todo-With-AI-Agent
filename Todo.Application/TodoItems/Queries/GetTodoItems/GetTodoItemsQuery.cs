using Microsoft.EntityFrameworkCore;
using Todo.Application.Common.Interfaces;
using Todo.Libraries.Models;

namespace Todo.Application.TodoItems.Queries.GetTodoItems
{
    public record GetTodoItemsQuery(Guid ListId) : IRequest<List<TodoItemDto>>;

    internal sealed class GetTodoItemsQueryHandler(ITodoDbContext context, IMapper mapper) : IRequestHandler<GetTodoItemsQuery, List<TodoItemDto>>
    {
        public async Task<List<TodoItemDto>> Handle(GetTodoItemsQuery request, CancellationToken cancellationToken)
        {
            var entities = await context.TodoItem
                .Where(x => x.ListId.Equals(request.ListId))
                .OrderByDescending(x => x.Created)
                .ToListAsync(cancellationToken);

            return mapper.Map<List<TodoItemDto>>(entities);
        }
    }
}
