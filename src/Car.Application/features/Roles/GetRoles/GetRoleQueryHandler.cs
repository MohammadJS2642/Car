using Car.Application.Interfaces;
using Car.Domain.Entities;
using MediatR;

namespace Car.Application.features.Roles.GetRoles;

public class GetRoleQueryHandler(IRoleRepository roleRepository) : IRequestHandler<GetRolesQuery, IEnumerable<Role?>>
{
    async Task<IEnumerable<Role?>> IRequestHandler<GetRolesQuery, IEnumerable<Role?>>.Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        return await roleRepository.GetRolesAsync();
    }
}
