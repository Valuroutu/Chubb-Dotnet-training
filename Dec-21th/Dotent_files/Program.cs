
using ConsoleApp2;
using System.ComponentModel.DataAnnotations;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine("Employee Details");
        Employee emp = new Employee();
        emp.Name = "Santosh kumar";
        emp.Department = "CSE";
        emp.Salary = 85000;
        emp.DisplayDetails();

        int num1 = 6;
        int num2 = 8;

        Calculator cal = new Calculator();


        Console.WriteLine("Calculator");


        Console.WriteLine($"Addition of {num1},{num2} is {cal.add(num1, num2)}");

        

        cal.sub(num1, num2);

        cal.mul(num1, num2);

        cal.div(num1, num2);

        Console.WriteLine("Two Student details");

        Student s1 = new Student();
        Student s2 = new Student();

        s1.StudentID = 1;
        s1.Name = "santosh";
        s1.Marks = [87, 88, 89];

        s2.StudentID = 2;
        s2.Name = "josh";
        s2.Marks = [87, 88, 89];

        s1.CalculateTotal(s1.Marks);
        s1.CalculateAverage(s1.Marks);

        s2.CalculateTotal(s2.Marks);
        s2.CalculateAverage(s2.Marks);


        Console.WriteLine("Rectangle Details");

        Rectangle rec = new Rectangle();

        rec.length = 20;

        rec.width = 40;

        rec.CalculateArea(rec.length, rec.width);

        rec.CalculatePerimeter(rec.length, rec.width);


        Console.WriteLine("Vehicles Details");


        Vehicle v1 = new Vehicle();

        v1.RegistrationNumber = "AP 1234";
        v1.Brand = "Toyota";
        v1.Model = "Innova";
        v1.Speed = 40;

        Vehicle v2 = new Vehicle();

        v2.RegistrationNumber = "AP 678";
        v2.Brand = "Honda";
        v2.Model = "City";
        v2.Speed = 60;

        v1.Accelerate(20);
        v2.Brake(30);

        Console.WriteLine("Vehicle 1 Details:");
        v1.DisplayDetails();

        Console.WriteLine("Vehicle 2 Details:");
        v2.DisplayDetails();



        Console.WriteLine("Book Details");

        Book b1 = new Book();

        b1.BookId = 101;
        b1.Title = "C#";
        b1.Author = "Santosh";

        Book b2 = new Book();

        b2.BookId = 102;
        b2.Title = "Python";
        b2.Author = "josh";

        b1.BorrowBook();
        b2.BorrowBook();

        Console.WriteLine("Book 1 Details:");
        b1.DisplayDetails();

        Console.WriteLine("Book 2 Details:");
        b2.DisplayDetails();

        b1.ReturnBook();

        Console.WriteLine("After Returning Book 1:");
        b1.DisplayDetails();




        Console.WriteLine("HotelDetails");

        Hotel h1 = new Hotel();

        h1.RoomNumber = 101;
        h1.RoomType = "Deluxe";
        h1.PricePerNight = 2500;

  
        Hotel h2 = new Hotel();

        h2.RoomNumber = 102;
        h2.RoomType = "Suite";
        h2.PricePerNight = 5000;

        Console.WriteLine("Room 1");

        h1.CheckIn();
        h1.DisplayDetails();

        Console.WriteLine($"Total Bill: Rs. {h1.CalculateBill(3)}");

        h1.CheckOut();

        Console.WriteLine("Room 2 ");

        h2.CheckIn();
        h2.DisplayDetails();

        Console.WriteLine($"Total Bill: Rs. {h2.CalculateBill(2)}");

        h2.CheckOut();




    }
}