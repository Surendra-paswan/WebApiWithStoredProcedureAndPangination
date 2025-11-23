using ProductApi.DTOs;
using ProductApi.Entities;

namespace ProductApi.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<(List<Product> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
        Task<int> CreateAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}