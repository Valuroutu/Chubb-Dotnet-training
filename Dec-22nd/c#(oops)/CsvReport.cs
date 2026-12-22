using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class CsvReport:IReport
    {
        public void Generate()
        {
            Console.WriteLine("Generating CSV report");
        }
    }
}
