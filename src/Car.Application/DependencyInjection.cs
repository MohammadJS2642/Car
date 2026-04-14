using Car.Application.ProductApp.AddProduct;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<AddProductCommandHandler>());
        return services;
    }
}
