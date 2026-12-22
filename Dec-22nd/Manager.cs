using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Manager : Employee
    {
        public int TeamSize { get; set; }

        public void ManageTeam()
        {
            Console.WriteLine($"{Name} is managing a team of {TeamSize} members.");
        }   
    }
}
