using Data.Models;

namespace Data.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> getAllProducts();
    }
}