using AutoOOP.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace AutoOOP.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$Type")]
    [JsonDerivedType(typeof(Car), "Car")]
    [JsonDerivedType(typeof(Truck), "Truck")]
    public abstract class Vehicle : IVehicleActions
    {
        public string Id { get; }
        public string Brand { get; }
        public string Model { get; }
        public int Year { get; }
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
                Console.WriteLine($"Start the {Brand} {Model} engine first!");
        }
    }
}
