using System.Collections.Generic;
using System.Threading.Tasks;
using HandsOn.Core.Entities;

namespace HandsOn.Core.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsWithCategoriesAsync();
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> GetPagedProductsAsync(int pageNumber, int pageSize);
    }
}
