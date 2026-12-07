using System.Text;
using OrderManagementSystem;

Console.OutputEncoding = Encoding.UTF8;

OrderService orderService = new();
Order[] orders =
[
    new Order
    {
        Id = 1,
        CustomerType = CustomerType.Regular,
        Items =
        {
            new OrderItem { Name = "Миша", UnitPrice = 499.95m, Quantity = 2 },
            new OrderItem { Name = "Клавіатура", UnitPrice = 800m, Quantity = 1 }
        }
    },
    new Order
    {
        Id = 2,
        CustomerType = CustomerType.Premium,
        Items = { new OrderItem { Name = "Монітор", UnitPrice = 3200m, Quantity = 1 } }
    },
    new Order
    {
        Id = 3,
        CustomerType = CustomerType.Vip,
        Items = { new OrderItem { Name = "Принтер", UnitPrice = 3750m, Quantity = 1 } }
    },
    new Order
    {
        Id = 4,
        CustomerType = CustomerType.Vip,
        IsExpressDelivery = true,
        Items = { new OrderItem { Name = "Принтер", UnitPrice = 3750m, Quantity = 1 } }
    },
    new Order { Id = 5, CustomerType = CustomerType.Regular },
    new Order
    {
        Id = 6,
        CustomerType = CustomerType.Regular,
        Items = { new OrderItem { Name = "Кабель", UnitPrice = 0m, Quantity = 1 } }
    },
    new Order
    {
        Id = 7,
        CustomerType = CustomerType.Regular,
        Items = { new OrderItem { Name = "Адаптер", UnitPrice = 200m, Quantity = 0 } }
    }
];

foreach (Order order in orders)
{
    orderService.ProcessOrder(order);
    Console.WriteLine();
}
