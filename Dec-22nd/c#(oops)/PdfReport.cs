using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class PdfReport:IReport
    {
        public void Generate()
        {
            Console.WriteLine("Generating PDF report");
        }
    }
}
