using AutoOOP.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoOOP.Models
{
    public abstract class Vehicle : IVehicleActions
    {
        public string Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        protected bool IsEngineOn { get; set; }

        protected Vehicle(string id, string brand, string model, int year)
        {
            Id = id;
            Brand = brand;
            Model = model;
            Year = year;
            IsEngineOn = false;
        }

        public abstract void StartEngine();
        public void StopEngine()
        {
            IsEngineOn = false;
            Console.WriteLine($"{Brand} {Model} engine stopped.");
        }

        public virtual void Drive()
        {
            if (IsEngineOn)
                Console.WriteLine($"{Brand} {Model} is driving.");
            else
                Console.WriteLine("Start the engine first!");
        }
    }
}
