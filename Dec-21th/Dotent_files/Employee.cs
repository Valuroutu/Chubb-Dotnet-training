using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Employee
    {
        public int ID{ get; }
        public string Name { get; set; } = "";
        public string Department { get; set; } = "";
        public int Salary { get; set; }

        public void DisplayDetails()
        {
            Console.WriteLine($"ID:{ID}");
            Console.WriteLine($"Name:{Name}");
            Console.WriteLine($"Department:{Department}");
            Console.WriteLine($"Salary:{Salary}");
        }

        
        
        
        

    } 
}
