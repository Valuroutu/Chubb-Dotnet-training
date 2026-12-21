using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Hotel
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; } = "";
        public double PricePerNight { get; set; }
        public bool IsOccupied { get; set; } = false;

        public void CheckIn()
        {
            if (!IsOccupied)
            {
                IsOccupied = true;
                Console.WriteLine($"Room {RoomNumber} checked in successfully.");
            }
            else
            {
                Console.WriteLine($"Room {RoomNumber} is already occupied.");
            }
        }

        public void CheckOut()
        {
            if (IsOccupied)
            {
                IsOccupied = false;
                Console.WriteLine($"Room {RoomNumber} checked out successfully.");
            }
            else
            {
                Console.WriteLine($"Room {RoomNumber} is already available.");
            }
        }

        public double CalculateBill(int nights)
        {
            return PricePerNight * nights;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Room Number: {RoomNumber}");
            Console.WriteLine($"Room Type: {RoomType}");
            Console.WriteLine($"Price Per Night: {PricePerNight}");
            Console.WriteLine($"Occupied: {IsOccupied}");
        }
    }
}
