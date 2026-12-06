using GenericUnitOfWork.Domain.Models.Common;

namespace GenericUnitOfWork.Domain.Models.Entities
{
    public sealed class Product : BaseEntity
    {
        public Product()
        {
            Id = Guid.CreateVersion7();
        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; }
    }
}
