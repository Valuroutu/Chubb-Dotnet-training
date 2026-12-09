using OrderManagement.Models;
using OrderManagement.Services;

OrderService orderService = new(new PercentageDiscountCalculator());

while (true)
{
    Console.WriteLine("\nOrder Management");
    Console.WriteLine("1. Create an order");
    Console.WriteLine("2. Display all orders");
    Console.WriteLine("3. Search for an order by ID");
    Console.WriteLine("4. Cancel an order");
    Console.WriteLine("5. Exit");
    Console.WriteLine("6. Complete an order");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();
    if (choice is null || choice.Trim() == "5")
    {
        Console.WriteLine("Goodbye!");
        return;
    }

    switch (choice.Trim())
    {
        case "1":
        {
            string? customerName = ReadRequiredText("Customer name: ");
            if (customerName is null) return;

            string? productName = ReadRequiredText("Product name: ");
            if (productName is null) return;

            int? quantity = ReadPositiveInteger("Quantity: ");
            if (quantity is null) return;

            decimal? unitPrice = ReadUnitPrice(quantity.Value);
            if (unitPrice is null) return;

            decimal? discountPercent = ReadDiscountPercent();
            if (discountPercent is null) return;

            try
            {
                Order order = orderService.CreateOrder(
                    customerName, productName, quantity.Value, unitPrice.Value, discountPercent.Value);
                Console.WriteLine($"Order created successfully. Order ID: {order.OrderID}");
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(exception.Message);
            }
            break;
        }
        case "2":
        {
            IReadOnlyList<Order> orders = orderService.GetAllOrders();
            if (orders.Count == 0)
            {
                Console.WriteLine("No orders found.");
            }
            else
            {
                foreach (Order order in orders)
                {
                    DisplayOrder(order);
                }
            }
            break;
        }
        case "3":
        case "4":
        case "6":
        {
            int? orderID = ReadPositiveInteger("Order ID: ");
            if (orderID is null) return;

            Order? order = orderService.FindOrder(orderID.Value);
            if (order is null)
            {
                Console.WriteLine($"Order {orderID.Value} not found.");
            }
            else if (choice.Trim() == "3")
            {
                DisplayOrder(order);
            }
            else
            {
                OrderStatus newStatus = choice.Trim() == "4"
                    ? OrderStatus.Cancelled
                    : OrderStatus.Completed;
                if (!orderService.TryChangeStatus(order, newStatus))
                {
                    Console.WriteLine(
                        $"Order {order.OrderID} is already {order.Status}. " +
                        "Only pending orders can be cancelled or completed.");
                }
                else
                {
                    Console.WriteLine(newStatus == OrderStatus.Cancelled
                        ? $"Order {order.OrderID} cancelled successfully."
                        : $"Order {order.OrderID} completed successfully.");
                }
            }
            break;
        }
        default:
            Console.WriteLine("Invalid option. Please choose 1 to 6.");
            break;
    }
}

static string? ReadRequiredText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input is null) return null;

        if (OrderValidator.IsValidName(input))
        {
            return input.Trim();
        }

        Console.WriteLine("Please enter a non-empty name.");
    }
}

static int? ReadPositiveInteger(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input is null) return null;

        if (int.TryParse(input, out int value) && OrderValidator.IsPositiveInteger(value))
        {
            return value;
        }

        Console.WriteLine("Please enter a positive whole number.");
    }
}

static decimal? ReadUnitPrice(int quantity)
{
    while (true)
    {
        Console.Write("Unit price: ");
        string? input = Console.ReadLine();
        if (input is null) return null;

        if (decimal.TryParse(input, out decimal value))
        {
            string? error = OrderValidator.ValidateUnitPrice(value, quantity);
            if (error is null)
                return value;

            Console.WriteLine(error);
            continue;
        }

        Console.WriteLine("Please enter a valid non-negative unit price.");
    }
}

static decimal? ReadDiscountPercent()
{
    while (true)
    {
        Console.Write("Discount percentage (0 to 100, Enter for 0): ");
        string? input = Console.ReadLine();
        if (input is null) return null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return 0m;
        }

        if (decimal.TryParse(input, out decimal value) && OrderValidator.IsValidDiscountPercent(value))
        {
            return value;
        }

        Console.WriteLine("Please enter a discount percentage from 0 to 100.");
    }
}

static void DisplayOrder(Order order)
{
    Console.WriteLine(
        $"Order ID: {order.OrderID} | Customer: {order.CustomerName} | " +
        $"Product: {order.ProductName} | Quantity: {order.Quantity} | " +
        $"Unit price: {order.UnitPrice:F2} | Status: {order.Status} | " +
        $"Discount: {order.DiscountPercent}% | Subtotal: {order.Subtotal:F2} | " +
        $"Discount amount: {order.DiscountAmount:F2} | Total: {order.Total:F2}");
}

