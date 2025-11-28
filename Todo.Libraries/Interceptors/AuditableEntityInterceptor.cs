using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Todo.Libraries.Interceptors
{
    public sealed class AuditableEntityInterceptor(TimeProvider provider) : SaveChangesInterceptor
    {
        private readonly TimeProvider _timeProvider = provider;

        void UpdateAudits(DbContext? context)
        {
            if (context == null) return;

            var entries = context.ChangeTracker.Entries<BaseAuditableEntity>();

            foreach (var entry in entries)
            {
                if (entry.State is EntityState.Added or EntityState.Modified)
                {
                    if (entry.State is EntityState.Added)
                    {
                        entry.Entity.Created = _timeProvider.GetUtcNow();
                    }
                    entry.Entity.LastModified = _timeProvider.GetUtcNow();
                }
            }
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            UpdateAudits(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            UpdateAudits(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
