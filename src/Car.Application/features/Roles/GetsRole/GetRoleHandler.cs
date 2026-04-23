using Car.Application.Interfaces;
using Car.Domain.Entities;
using MediatR;

namespace Car.Application.features.Roles.GetsRole;

public class GetRoleHandler(IRoleRepository roleRepository) : IRequestHandler<GetRoleQuery, Role?>
{
    public async Task<Role?> Handle(GetRoleQuery request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Name) && request.Id == 0)
        {
            return await roleRepository.FindRoleAsync(request.Name);
        }
        else if (string.IsNullOrEmpty(request.Name) && request.Id > 0)
        {
            return await roleRepository.GetRoleAsync(request.Id.Value);
        }
        else
        {
            throw new Exception("parameters are empty");
        }
    }
}
