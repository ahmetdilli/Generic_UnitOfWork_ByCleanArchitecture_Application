using GenericUnitOfWork.Application.Interfaces.Repositories;
using GenericUnitOfWork.Domain.Models.Entities;

namespace GenericUnitOfWork.API.Services
{
    public class ProductService : Interfaces.IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET ALL PRODUCTS
        public async Task<List<Product>> GetAllAsync()
        {
            var repository = _unitOfWork.Repository<Product>();

            return await repository.GetAllAsync();
        }

        // ADD PRODUCT
        public async Task AddAsync(Product product)
        {
            var repository = _unitOfWork.Repository<Product>();

            await repository.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();
        }

        // DELETE PRODUCT
        public async Task<bool> DeleteAsync(Guid id)
        {
            var repository = _unitOfWork.Repository<Product>();

            var deleted = await repository.DeleteByIdAsync(id);

            if (!deleted)
                return false;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
