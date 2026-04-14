using Car.Domain.Entities;
using Car.Domain.Interfaces;
using Car.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Repositories;

public class ProductRepository(CarDbContext context) : IProductRepository
{
    public async Task<int> AddProductAsync(Product product)
    {
        await context.Products.AddAsync(product);
        var saved = await context.SaveChangesAsync();
        return saved;
    }

    public Task DeleteProductAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistsProductAsync(string name)
    {
        var existsProduct = await context.Products.FirstOrDefaultAsync(x => x.Name == name);
        if (existsProduct == null)
            return false;
        return true;
    }

    public async Task<IEnumerable<Product?>?> GetAllProducts()
    {
        return await context.Products.ToListAsync();
    }

    public Task<Product?> GetProductAsync(Func<Action> query)
    {
        throw new NotImplementedException();
    }

    public Task UpdateProductAsync(Guid id, Product product)
    {
        throw new NotImplementedException();
    }
}
