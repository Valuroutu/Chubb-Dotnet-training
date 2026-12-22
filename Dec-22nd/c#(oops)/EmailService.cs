using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class EmailService
    {
        public void SendEmail()
        {
            Console.WriteLine("Sending email");
        }
        // Additional methods related to email operations can be added here
        //following single responsibility principle, this class should only handle email-related operations for employees.
    }
}
