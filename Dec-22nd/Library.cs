using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Library
    {
        private int AvailableBooks=50;

        public int availableBooks
        {
            get { return AvailableBooks; }
            
        }

        public void AddBooks(int count)
        {
            if (count > 0)
            {
                AvailableBooks += count;
            }
            else
            {
                Console.WriteLine("Invalid count");
            }
        }

        public void BorrowBooks(int count)
        {
            if (count > 0 && count <= AvailableBooks)
            {
                AvailableBooks -= count;
            }
            else
            {
                Console.WriteLine("Invalid count or not enough books available");
            }
        }


    }
}
