using OrderManagement.Core.Models;

namespace OrderManagement.Core.Interfaces
{
    /// <summary>
    /// Interface cho Product Repository
    /// </summary>
    public interface IProductRepository
    {
        Task<Product> CreateProductAsync(Product product);
        Task<Product?> GetProductByIdAsync(int id);
        Task<List<Product>> GetAllProductsAsync();
        Task<Product> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(int id);
        Task<Product?> GetProductByNameAsync(string name);
        Task<bool> ProductExistsAsync(int id);
    }
}
