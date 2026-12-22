using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class SalaryService
    {
        public void CalculateSalary()
        {
            Console.WriteLine($"Calculating salary for employee {emp.Name} with ID {emp.Id}");
        }

        // Additional methods related to salary can be added here
        //following single responsibility principle, this class should only handle salary-related operations for employees.
    }
}
