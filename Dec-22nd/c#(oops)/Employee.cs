using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public Employee(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }


    /*record Employee(int Id, string Name);*/



}
