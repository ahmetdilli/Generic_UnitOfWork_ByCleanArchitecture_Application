using GenericUnitOfWork.Application.Interfaces.Repositories;
using GenericUnitOfWork.Domain.Models.Common;
using Infra.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infra.Persistence.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<TEntity> _dbSet;
        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        // QUERY
        public IQueryable<TEntity> Query(bool tracking = false)
        {
            return tracking
                ? _dbSet
                : _dbSet.AsNoTracking();
        }

        // GET ALL
        public async Task<List<TEntity>> GetAllAsync(
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null,
            CancellationToken cancellationToken = default)
        {
            IQueryable<TEntity> query = _dbSet.AsNoTracking();

            if (queryModifier != null)
                query = queryModifier(query);

            return await query.ToListAsync(cancellationToken);
        }

        // GET BY ID
        public async Task<TEntity?> GetByIdAsync(
            object id,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(
                new object?[] { id },
                cancellationToken);
        }

        // FIRST OR DEFAULT
        public async Task<TEntity?> GetFirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null,
            CancellationToken cancellationToken = default)
        {
            IQueryable<TEntity> query = _dbSet.AsNoTracking();

            if (queryModifier != null)
                query = queryModifier(query);

            return await query.FirstOrDefaultAsync(
                predicate,
                cancellationToken);
        }

        // SINGLE OR DEFAULT
        public async Task<TEntity?> GetSingleOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null,
            CancellationToken cancellationToken = default)
        {
            IQueryable<TEntity> query = _dbSet.AsNoTracking();

            if (queryModifier != null)
                query = queryModifier(query);

            return await query.SingleOrDefaultAsync(
                predicate,
                cancellationToken);
        }

        // GET WHERE
        public async Task<List<TEntity>> GetWhereAsync(
            Expression<Func<TEntity, bool>> predicate,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null,
            CancellationToken cancellationToken = default)
        {
            IQueryable<TEntity> query = _dbSet.AsNoTracking();

            if (queryModifier != null)
                query = queryModifier(query);

            return await query
                .Where(predicate)
                .ToListAsync(cancellationToken);
        }

        // ANY
        public async Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(predicate, cancellationToken);
        }

        // COUNT
        public async Task<int> CountAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            return predicate == null
                ? await _dbSet.CountAsync(cancellationToken)
                : await _dbSet.CountAsync(predicate, cancellationToken);
        }

        // ADD
        public async Task AddAsync(
            TEntity entity,
            CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // ADD RANGE
        public async Task AddRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default)
        {
            await _dbSet.AddRangeAsync(entities, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // UPDATE
        public void Update(TEntity entity)
        {
            _dbSet.Update(entity);
        }

        // UPDATE RANGE
        public void UpdateRange(IEnumerable<TEntity> entities)
        {
            _dbSet.UpdateRange(entities);
        }

        // DELETE
        public void Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        // DELETE RANGE
        public void DeleteRange(IEnumerable<TEntity> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        // DELETE BY ID
        public async Task<bool> DeleteByIdAsync(
            object id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);

            if (entity == null)
                return false;

            _dbSet.Remove(entity);

            return true;
        }
    }
}
