namespace OrderManagementSystem;

internal static class OrderValidator
{
    internal static bool TryValidate(Order order, out string validationError)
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
}
