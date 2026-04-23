using Car.Application.Interfaces;
using MediatR;

namespace Car.Application.features.Roles.UpdateRoles;

public class UpdateRoleHandler(IRoleRepository roleRepository) : IRequestHandler<UpdateRoleCommand>
{
    public async Task Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var exists = await roleRepository.FindRoleAsync(request.Name);
        if (exists != null && exists.Id != request.Id)
            throw new Exception("role exists");
        var finded = await roleRepository.GetRoleAsync(request.Id)
            ?? throw new Exception("role not exists");

        finded.Name = request.Name;
        await roleRepository.UpdateAsync(finded);
    }
}
