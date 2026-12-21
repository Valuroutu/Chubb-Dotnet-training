using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Rectangle
    {
        public int length { get; set; }
        public int width { get; set; }

        public void CalculateArea(int l,int w)
        {
            Console.WriteLine($"Area of rectangle is {l * w}");
        }

        public void CalculatePerimeter(int l, int w)
        {
            Console.WriteLine($"Perimeter  of rectangle is {2*(l+w)}");
        }
    }
}
