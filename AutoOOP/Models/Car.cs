using System;
using System.Collections.Generic;
using System.Text;

namespace AutoOOP.Models
{
    public class Car : Vehicle
    {
        public int DoorCount { get; set; }

        public Car(string id, string brand, string model, int year, int doorCount)
            : base(id, brand, model, year)
        {
            DoorCount = doorCount;
        }

        public override void StartEngine()
        {
            IsEngineOn = true;
            Console.WriteLine($"Car {Brand} {Model} starts quietly with a button.");
        }
    }
}
