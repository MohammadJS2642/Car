namespace Car.Domain.Base;

public class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}
