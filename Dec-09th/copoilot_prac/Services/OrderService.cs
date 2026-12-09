using OrderManagement.Models;

namespace OrderManagement.Services;

class OrderService
{
    private readonly List<Order> orders = new();
    private readonly IDiscountCalculator discountCalculator;
    private int nextOrderID = 1;

    public OrderService(IDiscountCalculator discountCalculator)
    {
        ArgumentNullException.ThrowIfNull(discountCalculator);
        this.discountCalculator = discountCalculator;
    }

    public Order CreateOrder(
        string customerName, string productName, int quantity, decimal unitPrice, decimal discountPercent)
    {
        OrderValidator.Validate(customerName, productName, quantity, unitPrice, discountPercent);

        if (orders.Exists(order => order.OrderID == nextOrderID))
            throw new InvalidOperationException(
                $"Order {nextOrderID} already exists. Duplicate order IDs are not allowed.");

        Order order = new(discountCalculator)
        {
            OrderID = nextOrderID,
            CustomerName = customerName.Trim(),
            ProductName = productName.Trim(),
            Quantity = quantity,
            UnitPrice = unitPrice,
            DiscountPercent = discountPercent
        };
        orders.Add(order);
        nextOrderID++;
        return order;
    }

    public IReadOnlyList<Order> GetAllOrders() => orders.AsReadOnly();

    public Order? FindOrder(int orderID) => orders.Find(order => order.OrderID == orderID);

    public bool TryChangeStatus(Order order, OrderStatus newStatus)
    {
        if (newStatus != OrderStatus.Cancelled && newStatus != OrderStatus.Completed)
            throw new ArgumentOutOfRangeException(nameof(newStatus), "Choose Cancelled or Completed.");

        if (order.Status != OrderStatus.Pending)
            return false;

        order.Status = newStatus;
        return true;
    }

}
