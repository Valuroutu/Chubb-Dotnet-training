namespace OrderManagement.Services;

static class OrderValidator
{
    public static void Validate(
        string customerName, string productName, int quantity, decimal unitPrice, decimal discountPercent)
    {
        if (!IsValidName(customerName))
            throw new ArgumentException("Please enter a non-empty name.", nameof(customerName));
        if (!IsValidName(productName))
            throw new ArgumentException("Please enter a non-empty name.", nameof(productName));
        if (!IsPositiveInteger(quantity))
            throw new ArgumentOutOfRangeException(nameof(quantity), "Please enter a positive whole number.");

        string? priceError = ValidateUnitPrice(unitPrice, quantity);
        if (priceError is not null)
            throw new ArgumentException(priceError, nameof(unitPrice));
        if (!IsValidDiscountPercent(discountPercent))
            throw new ArgumentOutOfRangeException(
                nameof(discountPercent), "Please enter a discount percentage from 0 to 100.");
    }

    public static bool IsValidName(string? value) => !string.IsNullOrWhiteSpace(value);

    public static bool IsPositiveInteger(int value) => value > 0;

    public static bool IsValidDiscountPercent(decimal value) => value >= 0 && value <= 100;

    public static string? ValidateUnitPrice(decimal value, int quantity)
    {
        if (value < 0)
            return "Please enter a valid non-negative unit price.";

        try
        {
            _ = value * quantity;
            return null;
        }
        catch (OverflowException)
        {
            return "The order subtotal is too large. Please enter a lower unit price.";
        }
    }
}
