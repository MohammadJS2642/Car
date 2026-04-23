namespace Car.Domain.ValueObjects;

public abstract record Email
{
    protected Email(string name)
    {
        if (string.IsNullOrEmpty(name)) throw new ArgumentNullException("");
        if (!name.Contains('@')) throw new Exception("it's not email");
    }
}
