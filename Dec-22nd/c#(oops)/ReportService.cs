using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class ReportService
    {
       /* public void GenerateReport(string ReportType)
        {
            if (ReportType == "PDF")
            {
                Console.WriteLine("Generating PDF report");
            }
            else if (ReportType == "Excel")
            {
                Console.WriteLine("Generating Excel report");
            }

            //for adding new functionality ,we change the code -- breaks ocp(open and closed principle)
            else if(ReportType == "CSV")
            {
                Console.WriteLine("Generating CSV report");
            }
            
            
        }*/

        public void GenerateReport(IReport report)
        {
            report.Generate();
        }
    }
}
