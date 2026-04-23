using Car.Domain.Entities;

namespace Car.Domain.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product?>?> GetAllProducts();
    Task<Product?> GetProductAsync(Func<Action> query);
    Task<bool> ExistsProductAsync(string name);
    Task<int> AddProductAsync(Product product);
    Task UpdateProductAsync(Guid id, Product product);
    Task DeleteProductAsync(Guid id);
}
