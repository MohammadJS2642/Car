using Car.Domain.Entities;
using MediatR;
using System.Net;

namespace Car.Application.ProductApp.GetProducts;

public record GetProductsQuery() : IRequest<IEnumerable<Product?>?>;
