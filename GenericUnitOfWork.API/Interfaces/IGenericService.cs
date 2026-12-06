using GenericUnitOfWork.Domain.Models.Common;

namespace GenericUnitOfWork.API.Interfaces
{
    public interface IGenericService<TEntity> where TEntity : BaseEntity
    {
        Task<List<TEntity>> GetAllAsync();

        Task AddAsync(TEntity product);

        Task<bool> DeleteAsync(Guid id);
    }
}
