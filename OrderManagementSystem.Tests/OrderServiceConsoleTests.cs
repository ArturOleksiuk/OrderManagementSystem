using System.Globalization;

namespace OrderManagementSystem.Tests;

[CollectionDefinition("Console output", DisableParallelization = true)]
public class ConsoleOutputCollection
{
}

[Collection("Console output")]
public class OrderServiceConsoleTests
{
    [Fact]
    public void EmptyOrder_IsRejectedWithExpectedMessage()
    {
        var service = new OrderService();
        var order = new Order { Id = 17 };
        const string consoleMessage = "замовлення повинно містити щонайменше одну позицію.";
        const string exceptionMessage = "Замовлення повинно містити щонайменше одну позицію.";

        string output = CaptureProcessOrderOutput(service, order);
        var exception = Assert.Throws<ArgumentException>(() => service.GenerateInvoice(order));

        Assert.Equal(InvalidOrderOutput(order, consoleMessage), output);
        Assert.Equal(nameof(order), exception.ParamName);
        Assert.StartsWith(exceptionMessage, exception.Message);
    }

    [Theory]
    [InlineData(0, 1, "ціна товару «Кабель» повинна бути додатною.", "Ціна товару «Кабель» повинна бути додатною.")]
    [InlineData(-1, 1, "ціна товару «Кабель» повинна бути додатною.", "Ціна товару «Кабель» повинна бути додатною.")]
    [InlineData(100, 0, "кількість товару «Кабель» повинна бути додатною.", "Кількість товару «Кабель» повинна бути додатною.")]
    [InlineData(100, -1, "кількість товару «Кабель» повинна бути додатною.", "Кількість товару «Кабель» повинна бути додатною.")]
    public void InvalidItem_IsRejectedWithExpectedMessage(
        int unitPrice, int quantity, string consoleMessage, string exceptionMessage)
    {
        var service = new OrderService();
        var order = new Order
        {
            Id = 17,
            Items =
            {
                new OrderItem { Name = "Миша", UnitPrice = 500m, Quantity = 1 },
                new OrderItem { Name = "Кабель", UnitPrice = unitPrice, Quantity = quantity }
            }
        };

        string output = CaptureProcessOrderOutput(service, order);
        var exception = Assert.Throws<ArgumentException>(() => service.GenerateInvoice(order));

        Assert.Equal(InvalidOrderOutput(order, consoleMessage), output);
        Assert.Equal(nameof(order), exception.ParamName);
        Assert.StartsWith(exceptionMessage, exception.Message);
    }

    [Theory]
    [InlineData(CustomerType.Regular, 1000, false)]
    [InlineData(CustomerType.Premium, 3200, false)]
    [InlineData(CustomerType.Premium, 4000, false)]
    [InlineData(CustomerType.Vip, 3750, false)]
    [InlineData(CustomerType.Vip, 3750, true)]
    [InlineData(CustomerType.Regular, 1000, true)]
    public void ProcessOrder_PrintsSameInvoiceAsGenerateInvoice(
        CustomerType customerType, int unitPrice, bool isExpressDelivery)
    {
        var service = new OrderService();
        var order = new Order
        {
            Id = 17,
            CustomerType = customerType,
            IsExpressDelivery = isExpressDelivery,
            Items = { new OrderItem { Name = "Товар", UnitPrice = unitPrice, Quantity = 1 } }
        };

        string invoice = service.GenerateInvoice(order);
        string output = CaptureProcessOrderOutput(service, order);

        string expected = $"Оброблення замовлення №{order.Id}{Environment.NewLine}"
            + $"{invoice}{Environment.NewLine}"
            + $"Замовлення оброблено.{Environment.NewLine}";
        Assert.Equal(expected, output);
    }

    private static string InvalidOrderOutput(Order order, string message)
    {
        return $"Оброблення замовлення №{order.Id}{Environment.NewLine}"
            + $"Помилка: {message}{Environment.NewLine}";
    }

    private static string CaptureProcessOrderOutput(OrderService service, Order order)
    {
        TextWriter originalOutput = Console.Out;
        using var output = new StringWriter(CultureInfo.InvariantCulture);
        try
        {
            Console.SetOut(output);
            service.ProcessOrder(order);
            return output.ToString();
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }
}
