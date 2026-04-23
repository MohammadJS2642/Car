using Car.Domain.Base;
using Car.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Data;

public class CarDbContext(DbContextOptions<CarDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasKey(e => e.Id);
        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ChangeTracker.Entries<AuditableEntity>().ToList().ForEach(entry =>
        {
            switch (entry.State)
            {
                case EntityState.Detached:
                    break;
                case EntityState.Unchanged:
                    break;
                case EntityState.Deleted:
                    break;
                case EntityState.Modified:
                    entry.Entity.ModifiedBy = 1;
                    entry.Entity.ModifiedAt = DateTime.UtcNow;
                    break;
                case EntityState.Added:
                    entry.Entity.CreatedBy = 1;
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                default:
                    break;
            }
        });
        return base.SaveChangesAsync(cancellationToken);
    }

}
