using Microsoft.EntityFrameworkCore;
using Todo.Application.Common.Interfaces;
using Todo.Libraries.Models;

namespace Todo.Application.TodoItems.Queries.GetTodoItemById
{
    public record GetTodoItemByIdQuery(Guid ItemId) : IRequest<TodoItemDto>;

    internal sealed class GetTodoItemByIdQueryHandler(ITodoDbContext context, IMapper mapper) : IRequestHandler<GetTodoItemByIdQuery, TodoItemDto>
    {
        public async Task<TodoItemDto> Handle(GetTodoItemByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await context.TodoItem.FirstOrDefaultAsync(x => x.Id.Equals(request.ItemId), cancellationToken)
                ?? throw new InvalidOperationException("Todo item is not founded with this id.");

            return mapper.Map<TodoItemDto>(entity);
        }
    }
}
