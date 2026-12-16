using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync(string? search = null, decimal? minPrice = null, decimal? maxPrice = null);
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
    }
}