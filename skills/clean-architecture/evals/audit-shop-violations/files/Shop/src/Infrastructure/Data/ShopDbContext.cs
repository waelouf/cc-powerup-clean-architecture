using Microsoft.EntityFrameworkCore;
using Shop.ApplicationCore.Entities;

namespace Shop.Infrastructure.Data;

public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options) { }
    public DbSet<Order> Orders => Set<Order>();
}
