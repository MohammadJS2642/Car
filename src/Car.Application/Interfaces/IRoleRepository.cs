using Car.Domain.Entities;

namespace Car.Application.Interfaces;

public interface IRoleRepository
{
    Task<IEnumerable<Role?>> GetRolesAsync();
    Task<Role?> GetRoleAsync(int id);
    Task<Role?> FindRoleAsync(string name);
    Task<int> CreateAsync(Role role);
    Task<int> UpdateAsync(Role role);
    Task DeleteAsync(int id);
}
