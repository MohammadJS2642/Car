using Car.Domain.Entities;
using MediatR;

namespace Car.Application.features.Roles.GetRoles;

public record GetRolesQuery : IRequest<IEnumerable<Role?>>;
