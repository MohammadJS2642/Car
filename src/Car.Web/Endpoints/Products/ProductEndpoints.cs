using Car.Application.ProductApp.AddProduct;
using MediatR;

namespace Car.Web.Endpoints.Products;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("api/product");
        group.MapPost("", AddProduct);
    }

    private static IResult AddProduct(IMediator mediator, AddProductCommand request)
    {
        mediator.Send(request);
        return Results.Ok();
    }
}
