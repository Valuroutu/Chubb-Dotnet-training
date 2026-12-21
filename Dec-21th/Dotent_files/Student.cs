using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Student
    {
        public int StudentID { get; set; }
        public string Name { get; set; } = "";

        public int[] Marks { get; set; } = [];

        public int CalculateTotal(int[] marks)
        {
            int total = 0;
            for(int i = 0; i < marks.Length; i++)
            {
                total += marks[i];
            }
            return total;
        }

        public int CalculateAverage(int[] marks)
        {
            int total = 0;
            for (int i = 0; i < marks.Length; i++)
            {
                total += marks[i];
            }

            return total/marks.Length;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"ID:{StudentID}");
            Console.WriteLine($"Name:{Name}");
            for(int i = 0; i < Marks.Length; i++)
            {
                Console.WriteLine($"Mark{i}:{Marks[i]}");
            }
        }


    }
}
