namespace OrderManagementSystem.Tests;

public class OrderServiceInvoiceTests
{
    [Theory]
    [InlineData(CustomerType.Regular, "0,00", "1000,00", "1150,00")]
    [InlineData(CustomerType.Premium, "100,00", "900,00", "1050,00")]
    [InlineData(CustomerType.Vip, "200,00", "800,00", "950,00")]
    public void GenerateInvoice_AppliesCustomerDiscountAndStandardDelivery(
        CustomerType customerType, string discount, string discountedSubtotal, string total)
    {
        var service = new OrderService();
        var order = new Order
        {
            CustomerType = customerType,
            Items = { new OrderItem { UnitPrice = 1000m, Quantity = 1 } }
        };

        string[] invoiceLines = service.GenerateInvoice(order).Split(Environment.NewLine);

        Assert.Contains($"Тип клієнта: {customerType}", invoiceLines);
        Assert.Contains("Вартість товарів: 1000,00 грн", invoiceLines);
        Assert.Contains($"Знижка: {discount} грн", invoiceLines);
        Assert.Contains($"Вартість після знижки: {discountedSubtotal} грн", invoiceLines);
        Assert.Contains("Доставка (стандартна): 150,00 грн", invoiceLines);
        Assert.Contains($"До сплати: {total} грн", invoiceLines);
    }

    [Theory]
    [InlineData(374999, "2999,99", "150,00", "3149,99")]
    [InlineData(375000, "3000,00", "0,00", "3000,00")]
    [InlineData(375001, "3000,01", "0,00", "3000,01")]
    public void GenerateInvoice_UsesDiscountedSubtotalForFreeDeliveryThreshold(
        int unitPriceInKopiykas, string discountedSubtotal, string delivery, string total)
    {
        var service = new OrderService();
        var order = new Order
        {
            CustomerType = CustomerType.Vip,
            Items = { new OrderItem { UnitPrice = unitPriceInKopiykas / 100m, Quantity = 1 } }
        };

        string[] invoiceLines = service.GenerateInvoice(order).Split(Environment.NewLine);

        Assert.Contains($"Вартість після знижки: {discountedSubtotal} грн", invoiceLines);
        Assert.Contains($"Доставка (стандартна): {delivery} грн", invoiceLines);
        Assert.Contains($"До сплати: {total} грн", invoiceLines);
    }

    [Theory]
    [InlineData(CustomerType.Regular, 1000, "1000,00", "1300,00")]
    [InlineData(CustomerType.Vip, 3750, "3000,00", "3300,00")]
    [InlineData(CustomerType.Premium, 4000, "3600,00", "3900,00")]
    public void GenerateInvoice_ChargesForExpressDeliveryAtAnySubtotal(
        CustomerType customerType, int unitPrice, string discountedSubtotal, string total)
    {
        var service = new OrderService();
        var order = new Order
        {
            CustomerType = customerType,
            IsExpressDelivery = true,
            Items = { new OrderItem { UnitPrice = unitPrice, Quantity = 1 } }
        };

        string[] invoiceLines = service.GenerateInvoice(order).Split(Environment.NewLine);

        Assert.Contains($"Вартість після знижки: {discountedSubtotal} грн", invoiceLines);
        Assert.Contains("Доставка (експрес): 300,00 грн", invoiceLines);
        Assert.Contains($"До сплати: {total} грн", invoiceLines);
    }

    [Fact]
    public void GenerateInvoice_CombinesItemPricesAndQuantities()
    {
        var service = new OrderService();
        var order = new Order
        {
            Id = 17,
            CustomerType = CustomerType.Regular,
            Items =
            {
                new OrderItem { Name = "Миша", UnitPrice = 499.95m, Quantity = 2 },
                new OrderItem { Name = "Кабель", UnitPrice = 125.25m, Quantity = 3 }
            }
        };

        string[] invoiceLines = service.GenerateInvoice(order).Split(Environment.NewLine);

        Assert.Equal("Рахунок №17", invoiceLines[0]);
        Assert.Contains("  Миша: 2 × 499,95 грн = 999,90 грн", invoiceLines);
        Assert.Contains("  Кабель: 3 × 125,25 грн = 375,75 грн", invoiceLines);
        Assert.Contains("Вартість товарів: 1375,65 грн", invoiceLines);
        Assert.Equal("До сплати: 1525,65 грн", invoiceLines[^1]);
    }
}
