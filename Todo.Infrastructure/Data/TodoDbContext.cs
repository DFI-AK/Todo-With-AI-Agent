using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;

namespace Todo.Infrastructure.Data
{
    public sealed class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options), ITodoDbContext
    {
        public DbSet<TodoList> TodoList { get; set; }
        public DbSet<TodoItem> TodoItem { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
