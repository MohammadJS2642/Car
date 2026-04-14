using MediatR;

namespace Car.Application.ProductApp.AddProduct;

public record AddProductCommand(string Name, string? Description, decimal Price) : IRequest<Guid>;
