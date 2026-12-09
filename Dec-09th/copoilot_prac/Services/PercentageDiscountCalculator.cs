using OrderManagement.Models;

namespace OrderManagement.Services;

class PercentageDiscountCalculator : IDiscountCalculator
{
    public decimal Calculate(decimal subtotal, decimal discountPercent) =>
        decimal.Round(subtotal * (discountPercent / 100m), 2, MidpointRounding.AwayFromZero);
}
