namespace OrderManagementSystem;

public class OrderService
{
    public void ProcessOrder(Order order)
    {
        Console.WriteLine($"Оброблення замовлення №{order.Id}");

        if (!OrderValidator.TryValidate(order, out string validationError))
        {
            Console.WriteLine($"Помилка: {LowercaseFirstLetter(validationError)}");
            return;
        }

        InvoiceTotals totals = OrderCalculator.CalculateTotals(order);
        Console.WriteLine(InvoiceFormatter.Format(order, totals));
        Console.WriteLine("Замовлення оброблено.");
    }

    public string GenerateInvoice(Order order)
    {
        if (!OrderValidator.TryValidate(order, out string validationError))
        {
            throw new ArgumentException(validationError, nameof(order));
        }

        InvoiceTotals totals = OrderCalculator.CalculateTotals(order);
        return InvoiceFormatter.Format(order, totals);
    }

    private static string LowercaseFirstLetter(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        return char.ToLowerInvariant(value[0]) + value[1..];
    }
}
