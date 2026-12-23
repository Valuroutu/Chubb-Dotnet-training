/*using System;
using System.Collections;

class Program
{
    public static void Main(string[] args)
    {
        Hashtable employees = new Hashtable();

        // 1. Add elements
        employees.Add(101, "Rahul");
        employees.Add(102, "Priya");
        employees.Add(103, "Arjun");

        // 2. Add different data types
        employees.Add("Department", "IT");
        employees.Add("Active", true);

        // 3. Access a value with casting
        string name = (string)employees[101]!;
        Console.WriteLine(name);

        // 4. Update a value
        employees[102] = "Anjali";

        // 5. Remove an element
        employees.Remove(103);

        // 6. Check if a key exists
        Console.WriteLine(employees.ContainsKey(101));

        // 7. Check if a value exists
        Console.WriteLine(employees.ContainsValue("Rahul"));

        // 8. Safely add an element
        if (!employees.ContainsKey(104))
        {
            employees.Add(104, "Sneha");
        }

        // 9. Display all keys
        foreach (var key in employees.Keys)
        {
            Console.WriteLine(key);
        }

        // 10. Display all values
        foreach (var value in employees.Values)
        {
            Console.WriteLine(value);
        }

        // 11. Display key-value pairs
        foreach (DictionaryEntry emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 12. Count elements
        Console.WriteLine(employees.Count);

        // 13. Clear all elements
        employees.Clear();
    }
}*/

/*using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        HashSet<int> numbers = new HashSet<int>()
        {
            10, 20, 30, 40
        };

        // Add
        numbers.Add(50);

        // Add duplicate - returns False
        Console.WriteLine(numbers.Add(20));

        // Remove
        numbers.Remove(30);

        // Search
        Console.WriteLine(numbers.Contains(40));

        // Count
        Console.WriteLine(numbers.Count);

        // Display
        foreach (int n in numbers)
        {
            Console.WriteLine(n);
        }

        // Union
        HashSet<int> other = new HashSet<int>()
        {
            40, 50, 60, 70
        };

        numbers.UnionWith(other);

        Console.WriteLine(string.Join(", ", numbers));


        // Intersection
        numbers.IntersectWith(other);
        Console.WriteLine("Intersection: " + string.Join(", ", numbers));

        // Reset numbers
        numbers = new HashSet<int>() { 10, 20, 30, 40, 50 };

        // Difference
        numbers.ExceptWith(other);
        Console.WriteLine("Except: " + string.Join(", ", numbers));
    }
}*/

/*

using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        Stack<int> numbers = new Stack<int>();

        numbers.Push(10);
        numbers.Push(20);
        numbers.Push(30);
        numbers.Push(40);

        Console.WriteLine("Stack: " + string.Join(", ", numbers));

        Console.WriteLine("Peek: " + numbers.Peek()); // 40 -- read the element

        Console.WriteLine("After Peek: " + string.Join(", ", numbers));

        Console.WriteLine("Popped: " + numbers.Pop()); // 40 -- read the element and remove

        Console.WriteLine("After Pop: " + string.Join(", ", numbers));

        Console.WriteLine("Contains 20: " + numbers.Contains(20));

        Console.WriteLine("Count: " + numbers.Count);

        numbers.Push(50);

        Console.WriteLine("After Push: " + string.Join(", ", numbers));

        numbers.Clear();

        Console.WriteLine("After Clear - Count: " + numbers.Count);
    }


    // google --- amazon --- flipkart --- stackoverflow -- history object of browser
}*/
/*
using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        Queue<int> numbers = new Queue<int>();

        // Add elements
        numbers.Enqueue(10);
        numbers.Enqueue(20);
        numbers.Enqueue(30);
        numbers.Enqueue(40);

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Read first element
        Console.WriteLine("Peek: " + numbers.Peek());

        // Remove first element
        Console.WriteLine("Removed: " + numbers.Dequeue());

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Search
        Console.WriteLine("Contains 20: " + numbers.Contains(20));

        // Count
        Console.WriteLine("Count: " + numbers.Count);

        // Add another element
        numbers.Enqueue(50);

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Clear
        numbers.Clear();

        Console.WriteLine("Count: " + numbers.Count);
    }
}*/

/*

using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        SortedDictionary<int, string> employees =
            new SortedDictionary<int, string>();

        // 1. Add elements in random order
        employees.Add(104, "Sneha");
        employees.Add(102, "Priya");
        employees.Add(105, "Kiran");
        employees.Add(101, "Rahul");
        employees.Add(103, "Arjun");

        // 2. Display all elements
        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 3. Access by key
        Console.WriteLine("Employee: " + employees[102]);

        // 4. Update a value
        employees[102] = "Anjali";

        // 5. Remove an element
        employees.Remove(103);

        // 6. Search by key
        Console.WriteLine("Key exists: " + employees.ContainsKey(101));

        // 7. Search by value
        Console.WriteLine("Value exists: " + employees.ContainsValue("Rahul"));

        // 8. Safely retrieve an element
        if (employees.TryGetValue(104, out string? name))
        {
            Console.WriteLine("Found: " + name);
        }

        // 9. Count elements
        Console.WriteLine("Count: " + employees.Count);

        // 10. Display updated collection
        Console.WriteLine("Updated collection:");

        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 11. Clear collection
        employees.Clear();
    }
}*/

using ConsoleApp5;
using System;
using System.Collections.Generic;


class Program
{
    public static void Main(string[] args)
    {
        //1.Inventory Management
        /*
        List<Product> products = new List<Product>()
    {
    new Product { Id = 101, Name = "Laptop", Price = 55000, Quantity = 10 },
    new Product { Id = 102, Name = "Mouse", Price = 800, Quantity = 25 },
    new Product { Id = 103, Name = "Keyboard", Price = 1500, Quantity = 15 },
    new Product { Id = 104, Name = "Monitor", Price = 12000, Quantity = 3 },
    new Product { Id = 105, Name = "Webcam", Price = 3000, Quantity = 2 }
    };



        int newId = 106;
        bool exists = false;

        foreach (Product p in products)
        {
            if (p.Id == newId)
            {
                exists = true;
                break;
            }
        }

        if (!exists)
        {
            products.Add(new Product
            {
                Id = 106,
                Name = "Printer",
                Price = 15000,
                Quantity = 5
            });
            Console.WriteLine("Product added successfully");
        }
        else
        {
            Console.WriteLine("ID already exists");
        }


        

        int searchId = 102;
        bool found = false;

        foreach (Product p in products)
        {
            if (p.Id == searchId)
            {
                Console.WriteLine($"Found: {p.Name}");
                found = true;
                break;
            }
        }

        if (!found)
            Console.WriteLine("Product not found");


        

        int updateId = 103;
        found = false;

        foreach (Product p in products)
        {
            if (p.Id == updateId)
            {
                p.Quantity = 20;
                Console.WriteLine("Quantity updated");
                found = true;
                break;
            }
        }

        if (!found)
            Console.WriteLine("Product not found");


       

        int removeId = 105;
        found = false;

        for (int i = 0; i < products.Count; i++)
        {
            if (products[i].Id == removeId)
            {
                products.RemoveAt(i);
                Console.WriteLine("Product removed");
                found = true;
                break;
            }
        }

        if (!found)
            Console.WriteLine("Product not found");


       

        Console.WriteLine("\nProducts with quantity below 5:");

        foreach (Product p in products)
        {
            if (p.Quantity < 5)
            {
                Console.WriteLine($"{p.Name} - {p.Quantity}");
            }
        }


        

        int totalValue = 0;

        foreach (Product p in products)
        {
            totalValue += p.Price * p.Quantity;
        }

        Console.WriteLine($"\nTotal Inventory Value: {totalValue}");


      

        Product expensive = products[0];

        foreach (Product p in products)
        {
            if (p.Price > expensive.Price)
            {
                expensive = p;
            }
        }

        Console.WriteLine($"\nMost Expensive Product: {expensive.Name}");
        Console.WriteLine($"Price: {expensive.Price}");

        */


        /*













        //2.Department Management

        Dictionary<string, List<Employee>> departments =
            new Dictionary<string, List<Employee>>()
        {
            {
                "IT", new List<Employee>()
                {
                    new Employee { Id = 101, Name = "Rahul", Designation = "Developer" },
                    new Employee { Id = 102, Name = "Priya", Designation = "Tester" },
                    new Employee { Id = 103, Name = "Arjun", Designation = "Designer" }
                }
            },

            {
                "HR", new List<Employee>()
                {
                    new Employee { Id = 104, Name = "Sneha", Designation = "HR Manager" },
                    new Employee { Id = 105, Name = "Kiran", Designation = "HR Executive" }
                }
            },

            {
                "Operations", new List<Employee>()
                {
                    new Employee { Id = 106, Name = "Amit", Designation = "Coordinator" },
                    new Employee { Id = 107, Name = "Neha", Designation = "Supervisor" }
                }
            }
        };


     

        departments.Add("Finance", new List<Employee>()
{
    new Employee { Id = 108, Name = "Vijay", Designation = "Accountant" },
    new Employee { Id = 109, Name = "Pooja", Designation = "Analyst" }
});

        Console.WriteLine("New department added");


        

        departments["IT"].Add(new Employee
        {
            Id = 110,
            Name = "Ravi",
            Designation = "Developer"
        });

        Console.WriteLine("Employee added to IT");


        

        int searchId = 103;
        bool found = false;

        foreach (var department in departments)
        {
            foreach (Employee emp in department.Value)
            {
                if (emp.Id == searchId)
                {
                    Console.WriteLine("\nEmployee Found");
                    Console.WriteLine($"Name: {emp.Name}");
                    Console.WriteLine($"Department: {department.Key}");
                    Console.WriteLine($"Designation: {emp.Designation}");

                    found = true;
                    break;
                }
            }

            if (found)
                break;
        }

        if (!found)
        {
            Console.WriteLine("Employee not found");
        }


     

        int transferId = 101;
        Employee? transferEmployee = null;

       
        foreach (Employee emp in departments["IT"])
        {
            if (emp.Id == transferId)
            {
                transferEmployee = emp;
                break;
            }
        }

        
        if (transferEmployee != null)
        {
            departments["IT"].Remove(transferEmployee);
            departments["HR"].Add(transferEmployee);

            Console.WriteLine("\nEmployee transferred from IT to HR");
        }
        else
        {
            Console.WriteLine("\nEmployee not found in IT");
        }


       
        Console.WriteLine("\nEmployee Count:");

        foreach (var department in departments)
        {
            Console.WriteLine($"{department.Key}: {department.Value.Count}");
        }


        

        string highestDepartment = "";
        int highestCount = 0;

        foreach (var department in departments)
        {
            if (department.Value.Count > highestCount)
            {
                highestCount = department.Value.Count;
                highestDepartment = department.Key;
            }
        }

        Console.WriteLine($"\nHighest Employees: {highestDepartment}");
        Console.WriteLine($"Employee Count: {highestCount}");


        

        int totalEmployees = 0;

        foreach (var department in departments)
        {
            totalEmployees += department.Value.Count;
        }

        Console.WriteLine($"\nTotal Employees: {totalEmployees}");

        */



        /*


        Queue<Ticket> tickets = new Queue<Ticket>();

        tickets.Enqueue(new Ticket { TicketId = 101, Description = "Password reset", Status = "Pending" });
        tickets.Enqueue(new Ticket { TicketId = 102, Description = "Network issue", Status = "Pending" });
        tickets.Enqueue(new Ticket { TicketId = 103, Description = "Software installation", Status = "Pending" });
        tickets.Enqueue(new Ticket { TicketId = 104, Description = "Printer issue", Status = "Pending" });
        tickets.Enqueue(new Ticket { TicketId = 105, Description = "Email configuration", Status = "Pending" });
        
        Stack<Ticket> resolvedTickets = new Stack<Ticket>();


        

        tickets.Enqueue(new Ticket
        {
            TicketId = 106,
            Description = "System update",
            Status = "Pending"
        });

        Console.WriteLine("New ticket added");


        

        int processCount = 3;

        for (int i = 0; i < processCount; i++)
        {
            if (tickets.Count > 0)
            {
                Ticket current = tickets.Dequeue();

                current.Status = "Resolved";

                resolvedTickets.Push(current);

                Console.WriteLine($"Resolved Ticket: {current.TicketId}");
            }
        }


        

        Console.WriteLine("\nPending Tickets:");

        foreach (Ticket t in tickets)
        {
            Console.WriteLine($"{t.TicketId} - {t.Description} - {t.Status}");
        }


        

        Console.WriteLine("\nMost Recently Resolved Ticket:");

        if (resolvedTickets.Count > 0)
        {
            Ticket recent = resolvedTickets.Peek();

            Console.WriteLine($"{recent.TicketId} - {recent.Description} - {recent.Status}");
        }


        

        if (resolvedTickets.Count > 0)
        {
            Ticket reopened = resolvedTickets.Pop();

            reopened.Status = "Pending";

            tickets.Enqueue(reopened);

            Console.WriteLine("\nTicket reopened successfully");
        }


       

        Console.WriteLine("\nTicket Counts:");

        Console.WriteLine($"Pending Tickets: {tickets.Count}");

        Console.WriteLine($"Resolved Tickets: {resolvedTickets.Count}");

        */



        Dictionary<string, HashSet<string>> courses =
            new Dictionary<string, HashSet<string>>()
        {
            {
                "C#", new HashSet<string>()
                {
                    "Rahul", "Priya", "Amit"
                }
            },
            {
                "Angular", new HashSet<string>()
                {
                    "Priya", "Sneha", "Rahul"
                }
            },
            {
                "SQL", new HashSet<string>()
                {
                    "Amit", "Kiran", "Sneha"
                }
            }
        };


        // 1 & 2. Register a new participant and prevent duplicates

        Console.WriteLine("Register Participant:");

        bool added = courses["C#"].Add("Kiran");

        if (added)
            Console.WriteLine("Participant registered successfully");
        else
            Console.WriteLine("Participant already registered");


        // 3. Remove a participant from a course

        bool removed = courses["Angular"].Remove("Rahul");

        if (removed)
            Console.WriteLine("\nParticipant removed successfully");
        else
            Console.WriteLine("\nParticipant not found");


        // 4. Display all unique participants across courses

        HashSet<string> allParticipants = new HashSet<string>();

        foreach (var course in courses)
        {
            allParticipants.UnionWith(course.Value);
        }

        Console.WriteLine("\nAll Unique Participants:");

        foreach (string name in allParticipants)
        {
            Console.WriteLine(name);
        }


        // 5. Participants attending both C# and Angular

        HashSet<string> commonParticipants =
            new HashSet<string>(courses["C#"]);

        commonParticipants.IntersectWith(courses["Angular"]);

        Console.WriteLine("\nParticipants in both C# and Angular:");

        foreach (string name in commonParticipants)
        {
            Console.WriteLine(name);
        }


        // 6. Participants attending all three courses

        HashSet<string> allThree =
            new HashSet<string>(courses["C#"]);

        allThree.IntersectWith(courses["Angular"]);
        allThree.IntersectWith(courses["SQL"]);

        Console.WriteLine("\nParticipants attending all three courses:");

        foreach (string name in allThree)
        {
            Console.WriteLine(name);
        }


        // 7. Display course-wise participant count

        Console.WriteLine("\nCourse-wise Participant Count:");

        foreach (var course in courses)
        {
            Console.WriteLine($"{course.Key}: {course.Value.Count}");
        }


        // 8. Total number of unique participants

        HashSet<string> uniqueParticipants = new HashSet<string>();

        foreach (var course in courses)
        {
            uniqueParticipants.UnionWith(course.Value);
        }

        Console.WriteLine("\nTotal Unique Participants: " +
            uniqueParticipants.Count);

    }
}
