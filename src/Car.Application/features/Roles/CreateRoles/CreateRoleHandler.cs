using Car.Application.Interfaces;
using Car.Domain.Entities;
using MediatR;

namespace Car.Application.features.Roles.CreateRoles;

public class CreateRoleHandler(IRoleRepository roleRepository) : IRequestHandler<CreateRoleCommand, int>
{
    public async Task<int> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var exists = await roleRepository.FindRoleAsync(request.Name);
        if (exists != null)
            throw new Exception("role exists");

        var role = Role.Create(request.Name);
        var result = await roleRepository.CreateAsync(role);
        return result;
    }
}
