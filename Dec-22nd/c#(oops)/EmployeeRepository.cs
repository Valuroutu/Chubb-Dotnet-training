using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class EmployeeRepository
    {
        public void Save()
        {
            Console.WriteLine("Saving employee to database");
        }

        // Additional methods related to employee data access can be added here
        //following single responsibility principle, this class should only handle data access operations for employees.
    }
}
