using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public  class Vehicle
    {
        public int VehicleNumber { get; set; }
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";

        public Vehicle(int vehicleNumber, string brand, string model)
        {
            VehicleNumber = vehicleNumber;
            Brand = brand;
            Model = model;
        }

        public virtual void Start()
        {
            Console.WriteLine("Vehicle is started");
        }
    }

    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        public Car(int vehicleNumber, string brand, string model, int numberOfDoors): base(vehicleNumber, brand, model)
        {
            NumberOfDoors = numberOfDoors;
        }
        public override void Start()
        {
            Console.WriteLine("Car is started");
        }
    }

    public class Bike : Vehicle
    {
        public int EngineCapacity { get; set; }

        public Bike(int vehicleNumber, string brand, string model, int engineCapacity): base(vehicleNumber, brand, model)
        {
            EngineCapacity = engineCapacity;
        }
        public override void Start()
        {
            Console.WriteLine("Bike is started");
        }
    }

    public class Bus : Vehicle
    {
        public int SeatingCapacity { get; set; }


        public Bus(int vehicleNumber, string brand, string model, int seatingCapacity): base(vehicleNumber, brand, model)
        {
            SeatingCapacity = seatingCapacity;
        }
        public override void Start()
        {
            Console.WriteLine("Bus is started");
        }
    }
}
