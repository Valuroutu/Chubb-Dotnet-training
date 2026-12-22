/*using ConsoleApp4;
using System.Collections;
class Program
{
    public static void Main(string[] args)
    {
        Employee emp1 = new Employee(101,"Rahul");
        Employee emp2 = new Employee(101, "Rahul");


        Console.WriteLine(emp1==emp2);
        

        Car car = new Car();

        car.Start();
        car.Stop();



        ReportService service = new ReportService();

        service.GenerateReport(new PdfReport);

        service.GenerateReport(new ExcelReport);


        //new addition

        service.GenerateReport(new CsvReport);


        ArrayList items = new ArrayList();
        items.Add(100);
        items.Add(200);
        items.Add("santosh");

        //unboxing
        int first = (int)items[0];
        int second = (int)items[1];


        //reference type casting
        string name = (string)items[2];


        Console.WriteLine(first + second);
        Console.WriteLine(name);


    




    }




}*/


/*

using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        List<int> numbers = new List<int>()
        {
            10, 20, 30, 40, 50
        };

        // Add
        numbers.Add(60);

        // Add multiple values
        numbers.AddRange(new int[] { 70, 80 });

        // Insert at index 2
        numbers.Insert(2, 25);

        // Access an element
        Console.WriteLine(numbers[0]);

        // Update an element
        numbers[0] = 100;

        // Remove by value
        numbers.Remove(30);

        // Remove by index
        numbers.RemoveAt(1);

        // Check if a value exists
        Console.WriteLine(numbers.Contains(40));

        // Find index
        Console.WriteLine(numbers.IndexOf(40));

        // Count
        Console.WriteLine(numbers.Count);

        // Capacity
        Console.WriteLine(numbers.Capacity);

        // Sort
        numbers.Sort();

        // Reverse
        numbers.Reverse();

        // Display all values
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }

        for (int i = 2; i < numbers.Count; i++)
        {

        }

        // Clear the list
        numbers.Clear();
    }
}


//Distonary

 Dictionary<int, string> employees = new Dictionary<int, string>();

        // 1. Add elements
        employees.Add(101, "Rahul");
        employees.Add(102, "Priya");
        employees.Add(103, "Arjun");
        employees.Add(104, "Sneha");

        // 2. Access by key
        Console.WriteLine(employees[102]);

        // 3. Update a value
        employees[102] = "Anjali";

        // 4. Remove an element
        employees.Remove(103);

        // 5. Check if a key exists
        Console.WriteLine(employees.ContainsKey(101));

        // 6. Check if a value exists
        Console.WriteLine(employees.ContainsValue("Rahul"));

        // 7. Add without throwing a duplicate key exception
        bool added = employees.TryAdd(101, "Kiran");
        Console.WriteLine("Added: " + added);

        // 8. Safely retrieve a value
        if (employees.TryGetValue(999, out string? name))
        {
            Console.WriteLine(name);
        }
        else
        {
            Console.WriteLine("Employee not found");
        }

        // 9. Display all keys
        foreach (int key in employees.Keys)
        {
            Console.WriteLine(key);
        }

        // 10. Display all values
        foreach (string value in employees.Values)
        {
            Console.WriteLine(value);
        }

        // 11. Display all key-value pairs
        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 12. Count elements
        Console.WriteLine(employees.Count);

        // 13. Clear all elements
        employees.Clear();

        Console.WriteLine(employees.Count);
 */


using System;
using System.Collections.Generic;
using System.ComponentModel;

class Program
{
    public static void Main(string[] args)
    {

        Console.WriteLine("Assignment on list and dictonary");

        List<string> students = new List<string>()
        {
            "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
        };

        students.AddRange(new string[] { "santosh", "josh" });

        students.Insert(2, "Ramu");

        students.Remove("Arjun");

        students[students.IndexOf("Priya")] = "Anjali";

        Console.WriteLine(students.Contains("Sneha"));

        students.Sort();

        for (int i = 0; i < students.Count; i++)
        {
            Console.WriteLine(students[i]);
        }

        Console.WriteLine(students.Count);



        Console.WriteLine("Dictionary");

        Dictionary<string, int> products = new Dictionary<string, int>()
        {

            { "Laptop", 55000 },
            { "Mouse", 800 },
            { "Keyboard", 1500 },
            { "Monitor", 12000 },
            { "Headphones", 2500 }

    };

        products.Add("Webcam", 3000);

        products["Laptop"] = 52000;

        products.Remove("Mouse");

        Console.WriteLine($"Price of Monitor is {products["Monitor"]}");

        Console.WriteLine(products.ContainsKey("Printer"));

        bool add_keyboard = products.TryAdd("Keyboard", 5678);

        Console.WriteLine(add_keyboard);

        if (products.TryGetValue("printer", out int price))
        {
            Console.WriteLine(price);
        }
        else
        {
            Console.WriteLine("product not found");
        }

        foreach (var pro in products)
        {
            Console.WriteLine($"{pro.Key} - {pro.Value}");
        }


        Console.WriteLine(products.Count);


        Dictionary<string, List<string>> departments = new Dictionary<string, List<string>>()
        {
            {"IT",["Rahul", "Priya", "Arjun"] },{"HR",["Sneha", "Kiran"]},{ "Finance",["Amit","Neha"]}

        };

        departments["IT"].Add("Santosh");

        departments["HR"].Remove("Kiran");

        departments.Add("Marketing", new List<string>()
{
    "Josh", "Ram"
});

        foreach (string employee in departments["IT"])
        {
            Console.WriteLine(employee);
        }

        foreach (var department in departments)
        {
            Console.WriteLine(
                $"{department.Key} : {department.Value.Count} employees"
            );
        }


        foreach (var department in departments)
        {
            Console.WriteLine(department.Key);

            foreach (string employee in department.Value)
            {
                Console.WriteLine("  " + employee);
            }
        }












    }
}