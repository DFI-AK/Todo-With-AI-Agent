using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;
using Todo.Infrastructure.Data;

namespace Todo.Infrastructure.Repositories
{
    internal sealed class TodoItemRepository(ILogger<TodoItemRepository> logger, TodoDbContext context) : IDataOperation<TodoItem>
    {
        private readonly ILogger<TodoItemRepository> _logger = logger;
        private readonly TodoDbContext _context = context;

        public async ValueTask<TodoItem?> CreateAsync(TodoItem entity, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Creating todo items...");

            await _context.TodoItem.AddAsync(entity, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Todo item is created successfully.");

            return entity;
        }

        public async ValueTask<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deleting todo item..."); ;

            var entity = await _context.TodoItem.FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken)
                ?? throw new InvalidOperationException("Failed to find the item");

            _context.TodoItem.Remove(entity);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Todo list is deleted successfully.");

            return true;
        }

        public async ValueTask<IEnumerable<TodoItem>> ReadAllAsync(Guid? id = default, CancellationToken cancellation = default)
            => await _context.TodoItem
            .Where(x => x.Id.Equals(id))
            .OrderByDescending(x => x.Created)
            .ToListAsync(cancellationToken: cancellation);

        public async ValueTask<TodoItem?> ReadAsync(Guid id, CancellationToken cancellationToken = default)
            => await _context.TodoItem.FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);

        public async ValueTask<bool> UpdateAsync(TodoItem entity, CancellationToken cancellationToken = default)
        {
            var data = await _context.TodoItem.FirstOrDefaultAsync(x => x.Id.Equals(entity.Id), cancellationToken);

            if (data is null) return false;

            data.Title = entity.Title;
            data.Content = entity.Content;
            data.IsCompleted = entity.IsCompleted;

            _context.TodoItem.Update(data);

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
