using MediatR;

namespace Car.Application.Products.AddProduct;

public record AddProductCommand(string Name, string? Description, decimal Price) : IRequest<Guid>;
