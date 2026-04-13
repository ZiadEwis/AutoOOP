using AutoOOP.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoOOP.Services
{
    public class InventoryManager
    {
        private List<Vehicle> _vehicles = new List<Vehicle>();

        public void AddVehicle(Vehicle vehicle)
        {
            _vehicles.Add(vehicle);
            Console.WriteLine($"Added {vehicle.Brand} {vehicle.Model} to inventory.");
        }

        public void DisplayAll()
        {
            foreach (var vehicle in _vehicles)
            {
                Console.WriteLine($"{vehicle.Brand} {vehicle.Model} ({vehicle.Year})");
            }
        }
    }
}
