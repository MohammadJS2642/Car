using Car.Application.Interfaces;
using MediatR;

namespace Car.Application.features.Roles.DeleteRoles;

public class DeleteRoleHandler(IRoleRepository roleRepository) : IRequestHandler<DeleteRoleCommand>
{
    public async Task Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var finded = await roleRepository.GetRoleAsync(request.Id)
            ?? throw new Exception("role not exists");

        await roleRepository.DeleteAsync(request.Id);
    }
}
