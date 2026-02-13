using Microsoft.EntityFrameworkCore;
using Products.Domain.Products;
using Products.Domain.Users;
using Products.Infrastructure.Database.Mapping;

namespace Products.Infrastructure.Database;

public class ProductDbContext(
	DbContextOptions<ProductDbContext> options)
	: DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductCart> ProductCarts { get; set; }
    
    public DbSet<ProductCartItem> ProductCartItems { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(DatabaseConsts.Schema);
        
        modelBuilder.UseIdentityByDefaultColumns();

        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new ProductCartConfiguration());
        modelBuilder.ApplyConfiguration(new ProductCartItemConfiguration());
    }
}
