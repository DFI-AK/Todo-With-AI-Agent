using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;
using Todo.Infrastructure.Data;

namespace Todo.Infrastructure.Repositories
{
    public sealed class TodoListRepository(TodoDbContext context, ILogger<TodoListRepository> logger) : IDataOperation<TodoList>
    {
        private readonly TodoDbContext _context = context;
        private readonly ILogger<TodoListRepository> _logger = logger;

        public async ValueTask<TodoList?> CreateAsync(TodoList entity, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Creating todo list");
            await _context.TodoList.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Todo list is created successfully.");
            return entity;
        }

        public async ValueTask<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _context.TodoList.FindAsync([id], cancellationToken);

            if (entity == null)
            {
                _logger.LogWarning("Entity with id '{entityId}' not found.", id);
                return false;
            }

            _context.TodoList.Remove(entity);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Todo list is delete successfully.");

            return true;
        }

        public async ValueTask<IEnumerable<TodoList>> ReadAllAsync(Guid? id = default, CancellationToken cancellation = default)
        {
            if (!id.HasValue)
            {
                return await _context.TodoList
                    .Include(x => x.TodoItems)
                    .OrderByDescending(x => x.Created)
                    .AsNoTracking()
                    .ToListAsync(cancellation);
            }

            return await _context.TodoList
                .Where(x => x.Id.Equals(id.Value))
                .Include(x => x.TodoItems)
                .OrderByDescending(x => x.Created)
                .AsNoTracking()
                .ToListAsync(cancellation);
        }

        public async ValueTask<TodoList?> ReadAsync(Guid id, CancellationToken cancellationToken = default)
            => await _context.TodoList.Include(x => x.TodoItems).FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);

        public async ValueTask<bool> UpdateAsync(TodoList entity, CancellationToken cancellationToken = default)
        {
            var data = await _context.TodoList.FindAsync([entity.Id], cancellationToken);

            if (data is null)
            {
                _logger.LogWarning("Failed to update the todo list");
                return false;
            }

            data.Title = entity.Title;

            _context.TodoList.Update(data);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Todo list is updated successfully.");

            return true;
        }
    }
}
