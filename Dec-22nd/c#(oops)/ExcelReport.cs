using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class ExcelReport:IReport
    {
        public void Generate()
        {
            Console.WriteLine("Generating Excel report");
        }
    }
}
