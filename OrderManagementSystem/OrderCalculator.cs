namespace OrderManagementSystem;

internal static class OrderCalculator
{
    private const decimal PremiumDiscountRate = 0.10m;
    private const decimal VipDiscountRate = 0.20m;
    private const decimal StandardDeliveryCost = 150m;
    private const decimal ExpressDeliveryCost = 300m;
    private const decimal FreeDeliveryThreshold = 3000m;

    internal static InvoiceTotals CalculateTotals(Order order)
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
}

internal sealed record InvoiceTotals(
    decimal Subtotal,
    decimal Discount,
    decimal DiscountedSubtotal,
    decimal Delivery,
    decimal Total);
