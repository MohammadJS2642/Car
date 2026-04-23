using Car.Domain.Entities;
using MediatR;
using System.Net;

namespace Car.Application.features.Products.GetProducts;

public record GetProductsQuery() : IRequest<IEnumerable<Product?>?>;
