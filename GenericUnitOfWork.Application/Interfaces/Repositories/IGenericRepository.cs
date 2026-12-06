using GenericUnitOfWork.Domain.Models.Common;
using System.Linq.Expressions;

namespace GenericUnitOfWork.Application.Interfaces.Repositories
{
    public interface IGenericRepository<TEntity>  where TEntity : BaseEntity
    {
        // Query
        IQueryable<TEntity> Query(bool tracking = false);

        // Read
        Task<List<TEntity>> GetAllAsync(
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null,
            CancellationToken cancellationToken = default);

        Task<TEntity?> GetByIdAsync(
            object id,
            CancellationToken cancellationToken = default);

        Task<TEntity?> GetFirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null,
            CancellationToken cancellationToken = default);

        Task<TEntity?> GetSingleOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null,
            CancellationToken cancellationToken = default);

        Task<List<TEntity>> GetWhereAsync(
            Expression<Func<TEntity, bool>> predicate,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null,
            CancellationToken cancellationToken = default);

        // Check
        Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken cancellationToken = default);

        Task<int> CountAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            CancellationToken cancellationToken = default);

        // Insert
        Task AddAsync(
            TEntity entity,
            CancellationToken cancellationToken = default);

        Task AddRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default);

        // Update
        void Update(TEntity entity);

        void UpdateRange(IEnumerable<TEntity> entities);

        // Delete
        void Delete(TEntity entity);

        void DeleteRange(IEnumerable<TEntity> entities);

        Task<bool> DeleteByIdAsync(
            object id,
            CancellationToken cancellationToken = default);
    }
}
