using Car.Domain.ValueObjects;

namespace Car.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Usrename { get; set; }
    public Email Email { get; set; }
    public List<Role> Roles { get; set; }
}
