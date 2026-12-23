/*using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    public static void Main(string[] args)
    {
        List<int> numbers = new List<int>()
        {
            40, 10, 30, 20, 50, 20, 60
        };

        // 1. Where - Filter elements -- Language Integrated Query -- LINQ
        var filtered = numbers.Where(n => n > 30);
        Console.WriteLine("Filtered: " + string.Join(", ", filtered));

        // 2. Select - Transform elementsA
        var squares = numbers.Select(n => n * n);
        Console.WriteLine("Squares: " + string.Join(", ", squares));

        // 3. OrderBy - Ascending order
        var ascending = numbers.OrderBy(n => n);
        Console.WriteLine("Ascending: " + string.Join(", ", ascending));

        // 4. OrderByDescending - Descending order
        var descending = numbers.OrderByDescending(n => n);
        Console.WriteLine("Descending: " + string.Join(", ", descending));

        // 5. Distinct - Remove duplicates from result
        var unique = numbers.Distinct();
        Console.WriteLine("Unique: " + string.Join(", ", unique));

        // 6. Aggregate operations
        Console.WriteLine("Count: " + numbers.Count());
        Console.WriteLine("Sum: " + numbers.Sum());
        Console.WriteLine("Average: " + numbers.Average());
        Console.WriteLine("Maximum: " + numbers.Max());
        Console.WriteLine("Minimum: " + numbers.Min());

        // 7. First matching element
        Console.WriteLine("First match: " + numbers.First(n => n > 25));

        // 8. Last element
        Console.WriteLine("Last: " + numbers.Last());

        // 9. Any - Check if at least one element matches
        Console.WriteLine("Any above 50: " + numbers.Any(n => n > 50));

        // 10. All - Check if every element matches
        Console.WriteLine("All above 0: " + numbers.All(n => n > 0));

        // 11. Take - Retrieve first 3 elements
        var firstThree = numbers.Take(3);
        Console.WriteLine("Take: " + string.Join(", ", firstThree));

        // 12. Skip - Skip first 3 elements
        var remaining = numbers.Skip(3);
        Console.WriteLine("Skip: " + string.Join(", ", remaining));

        // 13. Combine multiple operations
        var result = numbers
            .Where(n => n > 20)
            .OrderByDescending(n => n)
            .Take(3);

        Console.WriteLine("Combined: " + string.Join(", ", result));
    }
}*/
/*

using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";
    public decimal Salary { get; set; }
}

class Program
{
    public static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 101, Name = "Rahul", Department = "IT", Salary = 60000 },
            new Employee { Id = 102, Name = "Priya", Department = "HR", Salary = 45000 },
            new Employee { Id = 103, Name = "Amit", Department = "IT", Salary = 80000 },
            new Employee { Id = 104, Name = "Sneha", Department = "HR", Salary = 50000 },
            new Employee { Id = 105, Name = "Kiran", Department = "Finance", Salary = 70000 }
        };

        // 1. Filtering
        Console.WriteLine("IT Employees:");

        var itEmployees = employees.Where(e => e.Department == "IT");

        foreach (var emp in itEmployees)
        {
            Console.WriteLine(emp.Name);
        }

        // 2. Projection - Retrieve only names
        var names = employees.Select(e => e.Name);

        Console.WriteLine("Names: " + string.Join(", ", names));

        // 3. Sorting
        Console.WriteLine("Sorted by Salary:");

        var sorted = employees.OrderByDescending(e => e.Salary);

        foreach (var emp in sorted)
        {
            Console.WriteLine($"{emp.Name} - {emp.Salary}");
        }

        // 4. Aggregation
        Console.WriteLine("Total Salary: " + employees.Sum(e => e.Salary));

        Console.WriteLine("Average Salary: " + employees.Average(e => e.Salary));

        Console.WriteLine("Maximum Salary: " + employees.Max(e => e.Salary));

        // 5. Find a particular employee
        var employee = employees.FirstOrDefault(e => e.Id == 103);

        Console.WriteLine("Employee Found: " + employee?.Name);

        // 6. Group by Department
        var groups = employees.GroupBy(e => e.Department);

        foreach (var group in groups)
        {
            Console.WriteLine("Department: " + group.Key);

            foreach (var emp in group)
            {
                Console.WriteLine(emp.Name);
            }
        }

        // 7. Department-wise salary aggregation
        foreach (var group in groups)
        {
            Console.WriteLine($"{group.Key} - {group.Sum(e => e.Salary)}");
        }

        // 8. Top 2 highest-paid employees
        var top = employees
            .OrderByDescending(e => e.Salary)
            .Take(2);

        foreach (var emp in top)
        {
            Console.WriteLine($"{emp.Name} - {emp.Salary}");
        }
    }
}*/

/*
using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DepartmentId { get; set; }
}

class Department
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
}

class Program
{
    public static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 101, Name = "Rahul", DepartmentId = 1 },
            new Employee { Id = 102, Name = "Priya", DepartmentId = 2 },
            new Employee { Id = 103, Name = "Amit", DepartmentId = 1 },
            new Employee { Id = 104, Name = "Sneha", DepartmentId = 3 },
            new Employee { Id = 105, Name = "Kiran", DepartmentId = 5 }
        };

        List<Department> departments = new List<Department>()
        {
            new Department { DepartmentId = 1, DepartmentName = "IT" },
            new Department { DepartmentId = 2, DepartmentName = "HR" },
            new Department { DepartmentId = 3, DepartmentName = "Finance" },
            new Department { DepartmentId = 4, DepartmentName = "Marketing" }
        };

        var result = employees.Join(
            departments,
            e => e.DepartmentId,
            d => d.DepartmentId,
            (e, d) => new
            {
                e.Name,
                d.DepartmentName
            }
        );

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Name} - {item.DepartmentName}");
        }


        var result =
            from e in employees
            join d in departments
            on e.DepartmentId equals d.DepartmentId
            select new
                {
                e.Name,
                d.DepartmentName
            };

        foreach (var item in result)
            {
                Console.WriteLine($"{item.Name} - {item.DepartmentName}");
                }
    }
}*/
/*
using ConsoleApp7;
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    public static void Main(string[] args)
    {
        string message = "Hello, World! Welcome to C# programming.";

        int wordCount = message.WordCount();
        Console.WriteLine($"Word Count: {wordCount}");

    }
}*/
/*
using System;

public static class NumberExtensions
{
    public static bool IsEven(this int number)
    {
        return number % 2 == 0;
    }

    public static int Square(this int number)
    {
        return number * number;
    }

    public static bool IsPositive(this int number)
    {
        return number > 0;
    }
}

class Program
{
    public static void Main(string[] args)
    {
        int number = 10;

        Console.WriteLine("Even: " + number.IsEven());

        Console.WriteLine("Square: " + number.Square());

        Console.WriteLine("Positive: " + number.IsPositive());
    }
}*/
/*
using System;
class Program
{
    public static void Main(string[] args)
    {
        object[] values = { 10, "Hello", 3.14, true, 'A' };

        foreach (var value in values)
        {
            switch (value)
            {
                case int i:
                    Console.WriteLine($"Integer: {i}");
                    break;
                case string s:
                    Console.WriteLine($"String: {s}");
                    break;
                case double d:
                    Console.WriteLine($"Double: {d}");
                    break;
                case bool b:
                    Console.WriteLine($"Boolean: {b}");
                    break;
                case char c:
                    Console.WriteLine($"Character: {c}");
                    break;
                default:
                    Console.WriteLine("Unknown type");
                    break;
            }
        }

    }
}*/

/*
using System;

class Program
{
    public static void Main(string[] args)
    {
        try
        {
            int a = 100;
            int b = 0;

            int result = a / b;
            // 1000 records -- they are in memory
            // some LINQ Statements
            // Exception

            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            // Freeing up your memory
            Console.WriteLine("Execution completed");
        }

        Console.WriteLine("Application continues...");
    }
}
*/
/*using System;

class Program
{
    public static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter a number: ");

            int number = int.Parse(Console.ReadLine()!);

            int result = 100 / number;

            Console.WriteLine("Result: " + result);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid integer");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Operation completed");
        }
    }
}*/
/*
using System;

class Program
{
    public static void RegisterStudent(int age)
    {
        if (age < 18)
        {
            throw new ArgumentException("Minimum age is 18");
        }

        Console.WriteLine("Registration successful");
    }

    public static void Main(string[] args)
    {
        try
        {
            RegisterStudent(15);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("Application continues");
    }
}*/

/*
using System;

class InsufficientStockException : Exception
{
    public InsufficientStockException(string message)
        : base(message)
    {
    }
}

class Program
{
    public static void PlaceOrder(int quantity)
    {
        int availableStock = 10;

        if (quantity > availableStock)
        {
            throw new InsufficientStockException(
                "Requested quantity exceeds available stock");
        }

        Console.WriteLine("Order placed successfully");
    }

    public static void Main(string[] args)
    {
        try
        {
            PlaceOrder(15);
        }
        catch (InsufficientStockException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}*/
/*
using ConsoleApp7;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

class Program
{
    public static void Main(string[] args)
    {
        List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Price = 80000, Quantity = 10, Category = "Electronics" },
            new Product { Id = 2, Name = "Smartphone", Price = 50000, Quantity = 15, Category = "Electronics" },
            new Product { Id = 3, Name = "Headphones", Price = 2000, Quantity = 30, Category = "Accessories" },
            new Product { Id = 4, Name = "Backpack", Price = 1500, Quantity = 25, Category = "Accessories" },
            new Product { Id = 5, Name = "Smartwatch", Price = 10000, Quantity = 5, Category = "Electronics" }
        };

        var expensiveProducts = products.Where(p => p.Price > 5000);
        Console.WriteLine("Expensive Products:");
        foreach (var product in expensiveProducts)
        {
            Console.WriteLine($"- {product.Name}: {product.Price}");
        }

        var productNames = products.Select(p => p.Name);
        Console.WriteLine("\nProduct Names: " + string.Join(", ", productNames));

        var sortedProducts = products.OrderByDescending(p => p.Price);
        Console.WriteLine("\nProducts Sorted by Price:");
        foreach (var product in sortedProducts)
        {
            Console.WriteLine($"- {product.Name}: {product.Price}");
        }

        Console.WriteLine("Top 3 Most Expensive Products:");
        var topExpensiveProducts = products
            .OrderByDescending(p => p.Price)
            .Take(3);
        foreach (var product in topExpensiveProducts)
        {
            Console.WriteLine($"- {product.Name}: {product.Price}");
        }
        var groupedByCategory = products.GroupBy(p => p.Category);


        Console.WriteLine("\nProducts Grouped by Category:");
        foreach (var group in groupedByCategory)
        {
            Console.WriteLine($"Category: {group.Key}");
            foreach (var product in group)
            {
                Console.WriteLine($"- {product.Name}: {product.Price}");
            }
        }
        Console.WriteLine("Average product price");
        var avg_price = products.Average(p => p.Price);
        Console.WriteLine(avg_price);

        var total_invertory_value=products.Sum(p => p.Price * p.Quantity);
        Console.WriteLine("Total inventory value: " + total_invertory_value);

        var products_5 = products.Where(p => p.Quantity < 5);
        Console.WriteLine("Products with quantity less than 5:");
        foreach (var product in products_5)
        {
            Console.WriteLine($"- {product.Name}: {product.Quantity}");
        }


        DeliveryCharge dc = new DeliveryCharge();
        int distance = 25;

        
        int standard = dc.CalculateDelivery(distance, dc.StandardDelivery);
        int express = dc.CalculateDelivery(distance, dc.ExpressDelivery);
        int premium = dc.CalculateDelivery(distance, dc.PremiumDelivery);

        Console.WriteLine($"Standard ({distance} km): {standard}"); 
        Console.WriteLine($"Express ({distance} km): {express}");   
        Console.WriteLine($"Premium ({distance} km): {premium}");





        TemperatureSensor sensor = new TemperatureSensor();

        sensor.TemperatureExceeded += temp => $"ALERT: Temperature exceeded 40°C ({temp}°C)!";

        sensor.UpdateTemperature(35); 
        sensor.UpdateTemperature(40); 
        sensor.UpdateTemperature(45); 

    }
}*/
/*
using System;

namespace ConsoleApp7
{
    public class TemperatureSensor
    {
        public int Temperature { get; set; }

        public delegate void TemperatureStatus(int temperature);

        public event TemperatureStatus? TemperatureExceeded;

        public void UpdateTemperature(int temperature)
        {
            Temperature = temperature;
            Console.WriteLine($"\nUpdated Temperature: {Temperature}°C");

            if (Temperature > 40 && TemperatureExceeded != null)
            {
                TemperatureExceeded(Temperature);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            TemperatureSensor sensor = new TemperatureSensor();

            sensor.TemperatureExceeded += SendAlert;
            sensor.TemperatureExceeded += LogTemperature;

            sensor.UpdateTemperature(30);
            sensor.UpdateTemperature(38);
            sensor.UpdateTemperature(42);
            sensor.UpdateTemperature(45);

            sensor.TemperatureExceeded -= SendAlert;

            sensor.UpdateTemperature(50);
        }

        static void SendAlert(int temperature)
        {
            Console.WriteLine($"[ALERT] High temperature detected: {temperature}°C!");
        }

        static void LogTemperature(int temperature)
        {
            Console.WriteLine($"[LOG] Recorded temperature exceedance: {temperature}°C");
        }
    }
}*/

/*using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp7
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = "";
        public int CourseId { get; set; }
    }

    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
            {
                new Student { StudentId = 101, Name = "Rahul", CourseId = 1 },
                new Student { StudentId = 102, Name = "Priya", CourseId = 2 },
                new Student { StudentId = 103, Name = "Amit", CourseId = 1 },
                new Student { StudentId = 104, Name = "Sneha", CourseId = 3 },
                new Student { StudentId = 105, Name = "Kiran", CourseId = 5 }
            };

            List<Course> courses = new List<Course>
            {
                new Course { CourseId = 1, CourseName = "C#" },
                new Course { CourseId = 2, CourseName = "Angular" },
                new Course { CourseId = 3, CourseName = "SQL" },
                new Course { CourseId = 4, CourseName = "Python" }
            };

            Console.WriteLine("Inner Join:");
            var innerJoin = from s in students
                            join c in courses on s.CourseId equals c.CourseId
                            select new { s.Name, c.CourseName };

            foreach (var item in innerJoin)
            {
                Console.WriteLine($"{item.Name} - {item.CourseName}");
            }

            Console.WriteLine("\nLeft Join:");
            var leftJoin = from s in students
                           join c in courses on s.CourseId equals c.CourseId into courseGroup
                           from c in courseGroup.DefaultIfEmpty()
                           select new
                           {
                               s.Name,
                               CourseName = c != null ? c.CourseName : "Not Assigned"
                           };

            foreach (var item in leftJoin)
            {
                Console.WriteLine($"{item.Name} - {item.CourseName}");
            }

            Console.WriteLine("\nGroup by CourseId:");
            var grouped = from s in students
                          group s by s.CourseId into g
                          select new
                          {
                              CourseId = g.Key,
                              Count = g.Count()
                          };

            foreach (var item in grouped)
            {
                Console.WriteLine($"CourseId: {item.CourseId}, Student Count: {item.Count}");
            }
        }
    }
}*/

/*using System;

namespace ConsoleApp7
{
    public static class StringExtensions
    {
        public static int WordCount(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return 0;

            return str.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public static string ReverseText(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            char[] chars = str.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        public static bool IsPalindrome(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            string cleaned = str.RemoveSpaces().ToLower();
            return cleaned == cleaned.ReverseText();
        }

        public static string RemoveSpaces(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            return str.Replace(" ", "");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "Welcome to C Sharp";
            string word = "madam";

            Console.WriteLine($"Text: \"{text}\"");
            Console.WriteLine($"WordCount: {text.WordCount()}");
            Console.WriteLine($"ReverseText: {text.ReverseText()}");
            Console.WriteLine($"IsPalindrome: {text.IsPalindrome()}");
            Console.WriteLine($"RemoveSpaces: {text.RemoveSpaces()}");

            Console.WriteLine($"\nWord: \"{word}\"");
            Console.WriteLine($"WordCount: {word.WordCount()}");
            Console.WriteLine($"ReverseText: {word.ReverseText()}");
            Console.WriteLine($"IsPalindrome: {word.IsPalindrome()}");
            Console.WriteLine($"RemoveSpaces: {word.RemoveSpaces()}");
        }
    }
}*/

/*using System;
using System.Collections.Generic;

namespace ConsoleApp7
{
    public class SupportTicket
    {
        public int TicketId { get; set; }
        public string Description { get; set; } = "";
        public int Priority { get; set; }
        public string Status { get; set; } = "";
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<SupportTicket?> tickets = new List<SupportTicket?>
            {
                new SupportTicket { TicketId = 101, Description = "Server down", Priority = 1, Status = "Open" },
                new SupportTicket { TicketId = 102, Description = "Payment delay", Priority = 2, Status = "In Progress" },
                new SupportTicket { TicketId = 103, Description = "UI alignment issue", Priority = 3, Status = "Open" },
                new SupportTicket { TicketId = 104, Description = "Typo in footer", Priority = 4, Status = "Closed" },
                new SupportTicket { TicketId = 105, Description = "Unknown error", Priority = 9, Status = "Open" },
                null
            };

            foreach (var ticket in tickets)
            {
                if (ticket is null)
                {
                    Console.WriteLine("Missing ticket detected (null).");
                    continue;
                }

                string classification = ticket.Priority switch
                {
                    1 => "Critical",
                    2 => "High",
                    3 => "Medium",
                    4 => "Low",
                    _ => "Invalid"
                };

                string alert = ticket is { Priority: 1, Status: "Open" }
                    ? " [URGENT: Critical & Open]"
                    : "";

                Console.WriteLine($"Ticket {ticket.TicketId} ({ticket.Description}) - Priority: {ticket.Priority} ({classification}), Status: {ticket.Status}{alert}");
            }
        }
    }
}*/

using System;

namespace ConsoleApp7
{
    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message) : base(message)
        {
        }
    }

    public class Product
    {
        public string Name { get; set; } = "Laptop";
        public int Stock { get; set; } = 20;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product();
            string[] testInputs = { "5", "-2", "50", "0", "abc" };

            foreach (var input in testInputs)
            {
                Console.WriteLine($"\nAttempting to order quantity: \"{input}\" (Available stock: {product.Stock})");
                try
                {
                    int quantity = int.Parse(input);

                    if (quantity <= 0)
                    {
                        throw new ArgumentException("Quantity must be greater than zero.");
                    }

                    if (quantity > product.Stock)
                    {
                        throw new InsufficientStockException($"Insufficient stock. Requested: {quantity}, Available: {product.Stock}.");
                    }

                    product.Stock -= quantity;
                    Console.WriteLine($"Order successful! Purchased {quantity} units. Remaining stock: {product.Stock}.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Invalid numeric input.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                catch (InsufficientStockException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Order processing completed");
                }
            }

            Console.WriteLine("\nEnter quantity to purchase:");
            string? userInput = Console.ReadLine();
            try
            {
                int quantity = int.Parse(userInput ?? "");

                if (quantity <= 0)
                {
                    throw new ArgumentException("Quantity must be greater than zero.");
                }

                if (quantity > product.Stock)
                {
                    throw new InsufficientStockException($"Insufficient stock. Requested: {quantity}, Available: {product.Stock}.");
                }

                product.Stock -= quantity;
                Console.WriteLine($"Order successful! Purchased {quantity} units. Remaining stock: {product.Stock}.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid numeric input.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (InsufficientStockException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Order processing completed");
            }
        }
    }
}