using Microsoft.EntityFrameworkCore;
using Todo.Domain.Entities;

namespace Todo.Application.Common.Interfaces
{
    public interface ITodoDbContext
    {
        DbSet<TodoList> TodoList { get; set; }
        DbSet<TodoItem> TodoItem { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
