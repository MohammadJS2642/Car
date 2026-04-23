namespace Car.Domain.Entities;

public class Permission
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string DisplayName { get; set; }
    public List<Role> Roles { get; set; }
}
