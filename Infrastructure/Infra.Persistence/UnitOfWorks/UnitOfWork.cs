using GenericUnitOfWork.Application.Interfaces.Repositories;
using GenericUnitOfWork.Domain.Models.Common;
using Infra.Persistence.Context;
using Infra.Persistence.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infra.Persistence.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();

        private IDbContextTransaction? _transaction;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------------------------
        // GENERIC REPOSITORY
        // ---------------------------------

        public IGenericRepository<TEntity> Repository<TEntity>()
            where TEntity : BaseEntity
        {
            var type = typeof(TEntity);

            if (!_repositories.TryGetValue(type, out var repository))
            {
                repository = new GenericRepository<TEntity>(_context);

                _repositories.Add(type, repository);
            }

            return (IGenericRepository<TEntity>)repository;
        }

        // ---------------------------------
        // SAVE CHANGES
        // ---------------------------------

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        // ---------------------------------
        // BEGIN TRANSACTION
        // ---------------------------------

        public async Task BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
                throw new InvalidOperationException(
                    "A transaction is already active.");

            _transaction = await _context.Database
                .BeginTransactionAsync(cancellationToken);
        }

        // ---------------------------------
        // COMMIT TRANSACTION
        // ---------------------------------

        public async Task CommitTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
                throw new InvalidOperationException(
                    "No active transaction.");

            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                await _transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await _transaction.RollbackAsync(cancellationToken);
                throw;
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // ---------------------------------
        // ROLLBACK TRANSACTION
        // ---------------------------------

        public async Task RollbackTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
                throw new InvalidOperationException(
                    "No active transaction.");

            try
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // ---------------------------------
        // DISPOSE
        // ---------------------------------

        public async ValueTask DisposeAsync()
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }

            // DbContext'in dispose işlemini DI Container yönetir.
        }
    }
}
