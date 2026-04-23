using MediatR;

namespace Car.Application.features.Roles.DeleteRoles;

public record DeleteRoleCommand(int Id) : IRequest;
