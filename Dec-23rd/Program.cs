/*using System;

class Program
{


    public delegate int Operation(int a, int b);

    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static int Subtract(int a, int b)
    {
        return a - b;
    }
    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    public static void Main(string[] args)
    {
        Operation op = Add;

        Console.WriteLine("Addition: " + op(5, 3));

        op = Subtract;

        Console.WriteLine("Subtraction: " + op(5, 3));

        op = Multiply;

        Console.WriteLine("Multiplication: " + op(5, 3));

    }
}*/
/*
using System;

class Program
{
    public delegate double DeliveryCharge(double distance);

    public static double StandardDelivery(double distance)
    {
        return distance * 10;
    }

    public static double ExpressDelivery(double distance)
    {
        return distance * 20;
    }

    public static void ProcessDelivery(double distance, DeliveryCharge calculate)
    {
        double charge = calculate(distance);

        Console.WriteLine("Delivery charge: " + charge);
    }

    public static void Main(string[] args)
    {
        ProcessDelivery(15, StandardDelivery);

        ProcessDelivery(15, ExpressDelivery);
    }
}*/


/*

using System;

class OrderService
{
    public delegate void OrderHandler(string orderId);

    public event OrderHandler? OrderPlaced;

    public void PlaceOrder(string orderId)
    {
        Console.WriteLine("Order placed: " + orderId);

        OrderPlaced?.Invoke(orderId);
    }
}

class Program
{
    public static void SendEmail(string orderId)
    {
        Console.WriteLine("Email sent for: " + orderId);
    }

    public static void SendSMS(string orderId)
    {
        Console.WriteLine("SMS sent for: " + orderId);
    }

    public static void NotifyWarehouse(string orderId)
    {
        Console.WriteLine("Warehouse notified: " + orderId);
    }

    public static void Main(string[] args)
    {
        OrderService service = new OrderService();

        // Subscribe to the event
        service.OrderPlaced += SendEmail;
        service.OrderPlaced += SendSMS;
        service.OrderPlaced += NotifyWarehouse;

        service.PlaceOrder("ORD101");

        // Unsubscribe from the event
        service.OrderPlaced -= SendSMS;

        Console.WriteLine();

        service.PlaceOrder("ORD102");
    }
}*/
/*
using System;

class Program
{
    public delegate int Operation(int a, int b);

    public static void Main(string[] args)
    {
        Operation add = (a, b) => a + b; // Lambda Expression

        Operation subtract = (a, b) => a - b;

        Operation multiply = (a, b) => a * b;

        Console.WriteLine("Addition: " + add(20, 10));

        Console.WriteLine("Subtraction: " + subtract(20, 10));

        Console.WriteLine("Multiplication: " + multiply(20, 10));


        Operation Calculate=(a, b) =>
        {
            if (b == 0)
            {
                Console.WriteLine("Division by zero is not allowed.");
                return 0;
            }
            return a / b;
        };

        Console.WriteLine("Division: " + Calculate(20, 10));
    }
}*/

using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        List<int> numbers = new List<int>()
        {
            10, 15, 20, 25, 30, 35, 40
        };

        // Find the first number greater than 25
        int result = numbers.Find(n => n > 25);

        Console.WriteLine("First match: " + result);

        // Find all even numbers
        List<int> even = numbers.FindAll(n => n % 2 == 0);

        Console.WriteLine("Even numbers: " + string.Join(", ", even));

        // Check whether any number is greater than 35
        bool exists = numbers.Exists(n => n > 35);

        Console.WriteLine("Exists: " + exists);

        // Remove all numbers below 25
        numbers.RemoveAll(n => n < 25);

        Console.WriteLine("Remaining: " + string.Join(", ", numbers));
    }
}