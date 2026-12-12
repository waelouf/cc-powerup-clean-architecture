using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.ApplicationCore.Entities;
using Shop.Infrastructure.Data;

namespace Shop.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly ShopDbContext _db;

    public OrdersController(ShopDbContext db) => _db = db;

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> Get(int id)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return order;
    }

    [HttpPost("{id}/checkout")]
    public async Task<IActionResult> Checkout(int id)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstAsync(o => o.Id == id);

        var total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        if (total > 500) total *= 0.9m; // 10% discount on large orders
        if (order.Items.Count == 0) return BadRequest("Empty order");

        order.Status = "Paid";
        await _db.SaveChangesAsync();
        return Ok(new { order.Id, Total = total });
    }
}
