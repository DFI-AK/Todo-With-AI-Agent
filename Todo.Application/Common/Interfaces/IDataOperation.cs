namespace Todo.Application.Common.Interfaces
{
    public interface IDataOperation<TEntity>
    {
        ValueTask<TEntity?> CreateAsync(TEntity entity, CancellationToken cancellationToken = default);

        ValueTask<TEntity?> ReadAsync(Guid id, CancellationToken cancellationToken = default);

        ValueTask<IEnumerable<TEntity>> ReadAllAsync(CancellationToken cancellation = default);

        ValueTask<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

        ValueTask<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
