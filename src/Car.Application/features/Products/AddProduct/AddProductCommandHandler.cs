using Car.Domain.Entities;
using Car.Domain.Interfaces;
using MediatR;

namespace Car.Application.features.Products.AddProduct;

public class AddProductCommandHandler(IProductRepository productRepository) : IRequestHandler<AddProductCommand, Guid>
{
    public async Task<Guid> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        var exists = await productRepository.ExistsProductAsync(request.Name);
        if (exists)
            throw new Exception("product exists");
        var product = Product.AddProduct(request.Name, request.Description, request.Price);
        var saved = await productRepository.AddProductAsync(product);
        if (saved != 0)
            throw new Exception("product not saved");
        return product.Id;
    }
}
