using MediatR;

namespace Car.Application.features.Roles.UpdateRoles;

public record UpdateRoleCommand(int Id, string Name) : IRequest;
