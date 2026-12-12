using Microsoft.EntityFrameworkCore;
using Shop.ApplicationCore.Entities;
using Shop.Infrastructure.Data;

namespace Shop.ApplicationCore.Services;

public class OrderService
{
    private readonly ShopDbContext _db;

    public OrderService(ShopDbContext db) => _db = db;

    public async Task<Order?> GetAsync(int id) =>
        await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
}
