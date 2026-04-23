using Car.Domain.Base;

namespace Car.Domain.Entities;

public class Role : AuditableEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Permission>? Permissions { get; set; }
    public List<User> Users { get; set; }

    protected Role() { }

    public static Role Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name));
        return new Role() { Name = name };
    }

    public static Role Update(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name));
        return new Role() { Name = name };
    }
}
