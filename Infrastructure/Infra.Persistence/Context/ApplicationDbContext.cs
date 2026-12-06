using GenericUnitOfWork.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistence.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
            
        }

        DbSet<Product> Products { get; set; }
    }
}
