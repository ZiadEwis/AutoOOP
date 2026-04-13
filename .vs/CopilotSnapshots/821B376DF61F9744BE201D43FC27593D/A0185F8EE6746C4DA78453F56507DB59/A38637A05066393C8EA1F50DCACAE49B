using System;
using System.Collections.Generic;
using System.Text;

namespace AutoOOP.Models
{
    public class Truck : Vehicle
    {
        public double CargoCapacity { get; set; }

        public Truck(string Id, string Brand, string Model, int Year, double Capacity)
            : base(Id, Brand, Model, Year)
        {
            this.CargoCapacity = Capacity;
        }

        public override void StartEngine()
        {
            IsEngineOn = true;
            Console.WriteLine($"Truck {Brand} {Model} starts with a loud roar. Checking cargo sensors...");
        }
    }
}
