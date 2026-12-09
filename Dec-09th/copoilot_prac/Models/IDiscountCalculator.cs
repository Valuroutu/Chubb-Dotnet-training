namespace OrderManagement.Models;

interface IDiscountCalculator
{
    decimal Calculate(decimal subtotal, decimal discountPercent);
}
