using ConsoleApp3;

public class Program
{
    static void Main(string[] args)
    {
        /*Employee emp1 = new Employee(1, "Santosh", "IT", 50000);
        emp1.DisplayDetails();

        Employee emp2=new Employee(2,"Josh", "HR", 60000);
        emp2.DisplayDetails();

        Employee emp1 = new Employee();

         emp1.Salary = 50000;

         Console.WriteLine($"Salary: {emp1.Salary}");

         emp1.Salary = -10000;

         Console.WriteLine($"Salary: {emp1.Salary}");*/

        /* Library library = new Library();

         Console.WriteLine($"Available Books: {library.availableBooks}");

         library.AddBooks(10);

         Console.WriteLine($"Available Books: {library.availableBooks}");

         library.BorrowBooks(20);

         Console.WriteLine($"Available Books: {library.availableBooks}");

         library.BorrowBooks(100);

         Console.WriteLine($"Available Books: {library.availableBooks}");



         Developer dev = new Developer();

         dev.ID = 101;
         dev.Name = "Rahul";
         dev.Salary = 60000;
         dev.ProgrammingLanguage = "C#";

         dev.DisplayDetails();
         dev.WriteCode();

         Console.WriteLine();

         Manager mgr = new Manager();

         mgr.ID = 102;
         mgr.Name = "Priya";
         mgr.Salary = 90000;
         mgr.TeamSize = 10;

         mgr.DisplayDetails();
         mgr.ManageTeam();
        */


        /*Delevoper2 dev2 = new Delevoper2("Rahul");

        Console.WriteLine($"Developer2 Name: {dev2.name}");*/

        /*

                Calculator calc = new Calculator();

                Console.WriteLine($"Addition: {calc.Add(10, 5)}");

                Console.WriteLine($"Addition: {calc.Add(10, 5, 9)}");

               Console.WriteLine($"Addition: {calc.Add(10.5, 5.5)}");


                Console.WriteLine($"Subtraction:{calc.Subtract(10, 5)}");

                Console.WriteLine($"Subtraction:{calc.Subtract(10, 5, 3)}");

                Console.WriteLine($"Subtraction:{calc.Subtract(10.5, 5.5)}");


                Console.WriteLine($"Multiply:{calc.Multiply(10, 5)}");

                Console.WriteLine($"Multiply:{calc.Multiply(10, 5, 3)}");

                Console.WriteLine($"Multiply:{calc.Multiply(10.5, 5.5)}");


                Console.WriteLine($"Divide :{calc.Divide(10, 5)}");

                Console.WriteLine($"Divide :{calc.Divide(10, 5, 2)}");

                Console.WriteLine($"Divide :{calc.Divide(10.5, 5.5)}");



                */


        /*

         Employee3 emp1 = new Developer3();
         Employee3 emp2 = new Manager3();
         Employee3 emp3 = new Tester3();

         emp1.Work();
         emp2.Work();
         emp3.Work();


         Report report1=new PdfReport();
         report1.Title = "Employee Report";
         report1.DisplayTitle();
         report1.Generate();


         Report report2 = new ExcelReport();
         report2.Title = "Employee Report";
         report2.DisplayTitle();
         report2.Generate();


         Report report3 = new CsvReport();
         report3.Title = "Employee Report";
         report3.DisplayTitle();
         report3.Generate();


         INotification notification;

         notification = new EmailNotification();
         notification.Send("This is an email notification");

         notification = new SmsNotification();
         notification.Send("This is an SMS notification");

         notification= new WhatsAppNotification();
         notification.Send("This is a WhatsApp notification");*/


        Patient p1 = new Patient(101, "Santosh", 22, 5, 2000);
        Patient p2 = new Patient(102, "Rahul", 25, 3, 1500);
        Patient p3 = new Patient(103, "Kiran", 130, 7, 2500);
        Patient p4 = new Patient();

        p1.DisplayDetails();
        p1.CalculateBill();

        p2.DisplayDetails();
        p2.CalculateBill();

        p3.DisplayDetails();
        p3.CalculateBill();

        p4.DisplayDetails();
        p4.CalculateBill();



        Inventory item = new Inventory();

        item.ItemId = 101;
        item.ItemName = "Laptop";

        item.AddStock(50);
        item.AddStock(-10);

        item.RemoveStock(20);
        item.RemoveStock(40);

        item.DisplayStock();




        Vehicle[] vehicles ={
        new Car(101, "Hyundai", "i20", 4),
        new Bike(102, "Honda", "Shine", 125),
        new Bus(103, "Tata", "Starbus", 50)};

        foreach (Vehicle vehicle in vehicles)
        {
            vehicle.Start();
        }

    }


        public class Square : Shape
    {
        public double Side { get; set; }

        public Square(double side)
        {
            Side = side;
        }

        public override double CalculateArea()
        {
            return Side * Side;
        }

        public override double CalculatePerimeter()
        {
            return 4 * Side;
        }
    }

}
