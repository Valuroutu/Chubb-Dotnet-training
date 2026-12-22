using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; } = "";
        
        public void WriteCode()
        {
            Console.WriteLine($"{Name} is writing code in {ProgrammingLanguage}");
        }

    }
}
