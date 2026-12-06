using GenericUnitOfWork.Application.Interfaces.Repositories;
using GenericUnitOfWork.Domain.Models.Entities;
using Infra.Persistence.Context;

namespace Infra.Persistence.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
