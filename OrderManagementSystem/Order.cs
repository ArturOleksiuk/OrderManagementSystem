namespace OrderManagementSystem;

public class Order
{
    public int Id { get; init; }
    public CustomerType CustomerType { get; init; }
    public bool IsExpressDelivery { get; init; }
    public List<OrderItem> Items { get; init; } = new();
}
