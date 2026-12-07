using System.Globalization;
using System.Text;

namespace OrderManagementSystem;

public class OrderService
{
    public void ProcessOrder(Order order)
    {
        Console.WriteLine($"Оброблення замовлення №{order.Id}");

        if (order.Items.Count == 0)
        {
            Console.WriteLine("Помилка: замовлення повинно містити щонайменше одну позицію.");
            return;
        }

        foreach (OrderItem item in order.Items)
        {
            if (item.UnitPrice <= 0)
            {
                Console.WriteLine($"Помилка: ціна товару «{item.Name}» повинна бути додатною.");
                return;
            }

            if (item.Quantity <= 0)
            {
                Console.WriteLine($"Помилка: кількість товару «{item.Name}» повинна бути додатною.");
                return;
            }
        }

        decimal subtotal = 0m;
        foreach (OrderItem item in order.Items)
        {
            subtotal += item.UnitPrice * item.Quantity;
        }

        decimal discount = 0m;
        if (order.CustomerType == CustomerType.Premium || order.CustomerType == CustomerType.Vip)
        {
            if (order.CustomerType == CustomerType.Premium)
            {
                discount = subtotal * 0.10m;
            }
            else
            {
                discount = subtotal * 0.20m;
            }
        }

        decimal discountedSubtotal = subtotal - discount;
        decimal delivery;
        if (order.IsExpressDelivery)
        {
            delivery = 300m;
        }
        else if (discountedSubtotal >= 3000m)
        {
            delivery = 0m;
        }
        else
        {
            delivery = 150m;
        }

        decimal total = discountedSubtotal + delivery;
        string invoice = FormatInvoice(order, subtotal, discount, discountedSubtotal, delivery, total);
        Console.WriteLine(invoice);
        Console.WriteLine("Замовлення оброблено.");
    }

    public string GenerateInvoice(Order order)
    {
        if (order.Items.Count == 0)
        {
            throw new ArgumentException("Замовлення повинно містити щонайменше одну позицію.", nameof(order));
        }

        decimal subtotal = 0m;
        foreach (OrderItem item in order.Items)
        {
            if (item.UnitPrice <= 0)
            {
                throw new ArgumentException($"Ціна товару «{item.Name}» повинна бути додатною.", nameof(order));
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentException($"Кількість товару «{item.Name}» повинна бути додатною.", nameof(order));
            }

            subtotal += item.UnitPrice * item.Quantity;
        }

        decimal discount = 0m;
        if (order.CustomerType == CustomerType.Premium)
        {
            discount = subtotal * 0.10m;
        }
        else if (order.CustomerType == CustomerType.Vip)
        {
            discount = subtotal * 0.20m;
        }

        decimal discountedSubtotal = subtotal - discount;
        decimal delivery = 150m;
        if (order.IsExpressDelivery)
        {
            delivery = 300m;
        }
        else if (discountedSubtotal >= 3000m)
        {
            delivery = 0m;
        }

        decimal total = discountedSubtotal + delivery;
        return FormatInvoice(order, subtotal, discount, discountedSubtotal, delivery, total);
    }

    private string FormatInvoice(Order order, decimal subtotal, decimal discount,
        decimal discountedSubtotal, decimal delivery, decimal total)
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
        invoice.AppendLine(culture, $"Вартість товарів: {subtotal:F2} грн");
        invoice.AppendLine(culture, $"Знижка: {discount:F2} грн");
        invoice.AppendLine(culture, $"Вартість після знижки: {discountedSubtotal:F2} грн");
        invoice.AppendLine(culture, $"Доставка ({deliveryType}): {delivery:F2} грн");
        invoice.Append(culture, $"До сплати: {total:F2} грн");
        return invoice.ToString();
    }
}
