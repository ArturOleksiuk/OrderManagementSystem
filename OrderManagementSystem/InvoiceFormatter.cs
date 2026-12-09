using System.Globalization;
using System.Text;

namespace OrderManagementSystem;

internal static class InvoiceFormatter
{
    internal static string Format(Order order, InvoiceTotals totals)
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
}
