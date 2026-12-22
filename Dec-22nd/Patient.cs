using System;
using System.Collections.Generic;
using System.Net.Cache;
using System.Text;

namespace ConsoleApp3
{
    internal class Patient
    {
        public int PatientId { get; set; }
        public string Name { get; set; } = "";

        private int age;
        public int NumberOfDays { get; set; }

        public int ChargePerDay { get; set; }

        /* get and set for age*/

        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0 && value <= 120)
                {
                    age  = value;
                }
                else
                {
                    Console.WriteLine("Invalid age");
                }
            }
        }


        public Patient()
        {
            Console.WriteLine("Default Constructor Executed with no parameters");
        }

        public Patient(int PatientId, string Name, int Age, int NumberOfDays, int ChargePerDay)
        {
            this.PatientId = PatientId;
            this.Name = Name;
            this.Age = Age  ;
            this.NumberOfDays = NumberOfDays;
            this.ChargePerDay = ChargePerDay;
            Console.WriteLine("Constructor Executed");
        }

        public void CalculateBill()
        {
            int totalBill = NumberOfDays * ChargePerDay;
            Console.WriteLine($"Total Bill for {Name} is: {totalBill}");
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Patient ID: {PatientId}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Number of Days: {NumberOfDays}");
            Console.WriteLine($"Charge per Day: {ChargePerDay}");
        }


    }
}
