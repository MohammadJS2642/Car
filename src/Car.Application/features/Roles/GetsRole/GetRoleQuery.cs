using Car.Domain.Entities;
using MediatR;

namespace Car.Application.features.Roles.GetsRole;

public record GetRoleQuery(string? Name, int? Id) : IRequest<Role?>;
