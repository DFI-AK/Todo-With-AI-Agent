using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Todo.Infrastructure.Repositories
{
    public sealed class TodoListRepository(TodoDbContext context, ILogger<TodoListRepository> logger, IUser currentUser) : IDataOperation<TodoList>
    {
        private readonly TodoDbContext _context = context;
        private readonly ILogger<TodoListRepository> _logger = logger;
        private readonly IUser _currentUser = currentUser;

        public async ValueTask<TodoList?> CreateAsync(TodoList entity, CancellationToken cancellationToken = default)
        {

            if (string.IsNullOrEmpty(_currentUser.Id)) throw new UnauthorizedAccessException();

            var parseUserId = Guid.TryParse(_currentUser.Id, out var userId);

            if (!parseUserId) throw new UnauthorizedAccessException();

            entity.UserId = userId;

            _logger.LogInformation("Creating todo list");

            await _context.TodoList.AddAsync(entity, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Todo list is created successfully.");

            return entity;
        }

        public async ValueTask<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _context.TodoList.FirstOrDefaultAsync(x => x.Id.Equals(id) && x.UserId.ToString() == _currentUser.Id, cancellationToken);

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
                    .Where(x => x.UserId.ToString() == _currentUser.Id)
                    .Include(x => x.TodoItems)
                    .OrderByDescending(x => x.Created)
                    .AsNoTracking()
                    .ToListAsync(cancellation);
            }

            return await _context.TodoList
                .Where(x => x.Id.Equals(id.Value) && x.UserId.ToString() == _currentUser.Id)
                .Include(x => x.TodoItems)
                .OrderByDescending(x => x.Created)
                .AsNoTracking()
                .ToListAsync(cancellation);
        }

        public async ValueTask<TodoList?> ReadAsync(Guid id, CancellationToken cancellationToken = default)
            => await _context.TodoList.Include(x => x.TodoItems).FirstOrDefaultAsync(x => x.Id.Equals(id) && x.UserId.ToString() == _currentUser.Id, cancellationToken);

        public async ValueTask<bool> UpdateAsync(TodoList entity, CancellationToken cancellationToken = default)
        {
            var data = await _context.TodoList.FirstOrDefaultAsync(x => x.Id.Equals(entity.Id) && x.UserId.ToString() == _currentUser.Id, cancellationToken);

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
