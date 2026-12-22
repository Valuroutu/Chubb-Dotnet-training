using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Employee
    {
        public int ID { get; }
        public string Name { get; set; } = "";
        public string Department { get; set; } = "";

        private decimal salary;

        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value > 0)
                {
                    salary = value;
                }
                else
                {
                    Console.WriteLine("Invalid salary");
                }
            }
        }

        
        public Employee()
        {
            Console.WriteLine("Default Constructor Executed with no parameters");
        }


        public Employee(int ID, string Name, string Department)
        {
            this.ID = ID;
            this.Name = Name;
            this.Department = Department;

            Console.WriteLine("Constructor Executed");
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"ID:{ID}");
            Console.WriteLine($"Name:{Name}");
            Console.WriteLine($"Department:{Department}");
           
        }






    }
}
