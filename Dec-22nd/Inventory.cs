using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Inventory
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = "";

        private int availableQuantity;

        public int AvailableQuantity
        {
            get { return availableQuantity; }
        }

        public void AddStock(int quantity)
        {
            if (quantity > 0)
            {
                availableQuantity += quantity;
                Console.WriteLine($"{quantity} stocks added. New quantity: {availableQuantity}");
            }
            else
            {
                Console.WriteLine("Invalid quantity to add.");
            }
        }

        public void RemoveStock(int quantity)
        {
            if (quantity > 0 && quantity <= availableQuantity)
            {
                availableQuantity -= quantity;
                Console.WriteLine($"{quantity} stocks removed. New quantity: {availableQuantity}");
            }
            else
            {
                Console.WriteLine("Invalid quantity or insufficient stock.");
            }
        }

        public void DisplayStock()
        {
            Console.WriteLine($"Item ID: {ItemId}");
            Console.WriteLine($"Item Name: {ItemName}");
            Console.WriteLine($"Available Quantity: {AvailableQuantity}");
        }

    }
}
