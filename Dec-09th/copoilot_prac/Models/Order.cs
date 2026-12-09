namespace OrderManagement.Models;

class Order
{
    private readonly IDiscountCalculator discountCalculator;

    public Order(IDiscountCalculator discountCalculator)
    {
        ArgumentNullException.ThrowIfNull(discountCalculator);
        this.discountCalculator = discountCalculator;
    }

    public int OrderID { get; set; }
    public string CustomerName { get; set; } = "";
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal Subtotal => decimal.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
    public decimal DiscountAmount => discountCalculator.Calculate(Subtotal, DiscountPercent);
    public decimal Total => Subtotal - DiscountAmount;
}
