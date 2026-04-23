using MediatR;

namespace Car.Application.features.Roles.CreateRoles;

public record CreateRoleCommand(string Name) : IRequest<int>;
