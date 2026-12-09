using System.Globalization;
using System.Text;

namespace OrderManagementSystem;

public class OrderService
{
    private const decimal PremiumDiscountRate = 0.10m;
    private const decimal VipDiscountRate = 0.20m;
    private const decimal StandardDeliveryCost = 150m;
    private const decimal ExpressDeliveryCost = 300m;
    private const decimal FreeDeliveryThreshold = 3000m;

    public void ProcessOrder(Order order)
    {
        Console.WriteLine($"Оброблення замовлення №{order.Id}");

        if (!TryValidateOrder(order, out string validationError))
        {
            Console.WriteLine($"Помилка: {LowercaseFirstLetter(validationError)}");
            return;
        }

        InvoiceTotals totals = CalculateTotals(order);
        Console.WriteLine(FormatInvoice(order, totals));
        Console.WriteLine("Замовлення оброблено.");
    }

    public string GenerateInvoice(Order order)
    {
        if (!TryValidateOrder(order, out string validationError))
        {
            throw new ArgumentException(validationError, nameof(order));
        }

        InvoiceTotals totals = CalculateTotals(order);
        return FormatInvoice(order, totals);
    }

    private static bool TryValidateOrder(Order order, out string validationError)
    {
        if (order.Items.Count == 0)
        {
            validationError = "Замовлення повинно містити щонайменше одну позицію.";
            return false;
        }

        foreach (OrderItem item in order.Items)
        {
            if (item.UnitPrice <= 0)
            {
                validationError = $"Ціна товару «{item.Name}» повинна бути додатною.";
                return false;
            }

            if (item.Quantity <= 0)
            {
                validationError = $"Кількість товару «{item.Name}» повинна бути додатною.";
                return false;
            }
        }

        validationError = string.Empty;
        return true;
    }

    private static string LowercaseFirstLetter(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        return char.ToLowerInvariant(value[0]) + value[1..];
    }

    private static InvoiceTotals CalculateTotals(Order order)
    {
        decimal subtotal = 0m;
        foreach (OrderItem item in order.Items)
        {
            subtotal += item.UnitPrice * item.Quantity;
        }

        decimal discount = CalculateDiscount(subtotal, order.CustomerType);
        decimal discountedSubtotal = subtotal - discount;
        decimal delivery = CalculateDelivery(order.IsExpressDelivery, discountedSubtotal);
        decimal total = discountedSubtotal + delivery;

        return new InvoiceTotals(subtotal, discount, discountedSubtotal, delivery, total);
    }

    private static decimal CalculateDiscount(decimal subtotal, CustomerType customerType)
    {
        return customerType switch
        {
            CustomerType.Premium => subtotal * PremiumDiscountRate,
            CustomerType.Vip => subtotal * VipDiscountRate,
            _ => 0m
        };
    }

    private static decimal CalculateDelivery(bool isExpressDelivery, decimal discountedSubtotal)
    {
        if (isExpressDelivery)
        {
            return ExpressDeliveryCost;
        }

        return discountedSubtotal >= FreeDeliveryThreshold ? 0m : StandardDeliveryCost;
    }

    private static string FormatInvoice(Order order, InvoiceTotals totals)
    {
        CultureInfo culture = CultureInfo.GetCultureInfo("uk-UA");
        StringBuilder invoice = new();
        invoice.AppendLine($"Рахунок №{order.Id}");
        invoice.AppendLine($"Тип клієнта: {order.CustomerType}");
        invoice.AppendLine("Товари:");
        foreach (OrderItem item in order.Items)
        {
            decimal lineTotal = item.UnitPrice * item.Quantity;
            invoice.AppendLine(culture, $"  {item.Name}: {item.Quantity} × {item.UnitPrice:F2} грн = {lineTotal:F2} грн");
        }

        string deliveryType = order.IsExpressDelivery ? "експрес" : "стандартна";
        invoice.AppendLine(culture, $"Вартість товарів: {totals.Subtotal:F2} грн");
        invoice.AppendLine(culture, $"Знижка: {totals.Discount:F2} грн");
        invoice.AppendLine(culture, $"Вартість після знижки: {totals.DiscountedSubtotal:F2} грн");
        invoice.AppendLine(culture, $"Доставка ({deliveryType}): {totals.Delivery:F2} грн");
        invoice.Append(culture, $"До сплати: {totals.Total:F2} грн");
        return invoice.ToString();
    }

    private sealed record InvoiceTotals(
        decimal Subtotal,
        decimal Discount,
        decimal DiscountedSubtotal,
        decimal Delivery,
        decimal Total);
}
