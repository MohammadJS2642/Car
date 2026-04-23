using Car.Application.features.Products.AddProduct;
using Car.Application.features.Roles.CreateRoles;
using Car.Application.features.Roles.DeleteRoles;
using Car.Application.features.Roles.GetRoles;
using Car.Application.features.Roles.GetsRole;
using Car.Application.features.Roles.UpdateRoles;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<AddProductCommandHandler>());

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreateRoleHandler>());
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<DeleteRoleHandler>());
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetRoleHandler>());
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<UpdateRoleHandler>());
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetRoleQueryHandler>());

        return services;
    }
}
