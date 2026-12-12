namespace Shop.ApplicationCore.Entities;

public class Order
{
    public int Id { get; set; }
    public string BuyerId { get; set; } = "";
    public string Status { get; set; } = "New";
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
