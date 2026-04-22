namespace Car.Domain.Entities;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool Deleted { get; set; }
    public DateTime ModifiedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public Guid ModifiedBy { get; set; }

    protected Product()
    {
    }

    public static Product AddProduct(string name, string? description, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exception("Name is empty!");
        if (price <= 0)
            throw new Exception("price must be greater than 0");

        return new Product
        {
            Name = name,
            Description = description,
            Price = price,
            Deleted = false,
        };
    }

    //public static void UpdateProduct()
    //{
    //    //ModifiedAt = DateTime.UtcNow;
    //}

    //public static void DeleteProduct()
    //{
    //Deleted = true;
    //}
}
