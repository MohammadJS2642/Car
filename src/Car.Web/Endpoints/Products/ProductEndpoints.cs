using Car.Application.features.Products.AddProduct;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Car.Web.Endpoints.Products;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("api/product");
        group.MapPost("/add", AddProduct);
        group.MapGet("", GetOKTest);
    }

    private static IResult GetOKTest()
    {
        return Results.Ok("OK");
    }

    private static async Task<IResult> AddProduct(IMediator mediator, AddProductCommand request)
    {
        //await mediator.Send(request);
        return Results.Ok();
    }
}
