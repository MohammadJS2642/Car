using MediatR;

namespace Car.Application.features.Products.AddProduct;

public record AddProductCommand(string Name, string? Description, decimal Price) : IRequest<Guid>;
