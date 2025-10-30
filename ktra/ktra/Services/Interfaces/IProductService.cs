using ktra.Models;
using ktra.Models;

namespace ktra.Services.Interfaces
{
    public interface IProductService
    {
        Task<PagedResult<Product>> GetPagedAsync(int pageNumber, int pageSize);
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}