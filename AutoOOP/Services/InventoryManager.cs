using AutoOOP.Data;
using AutoOOP.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoOOP.Services
{
    public class InventoryManager
    {
        private readonly List<Vehicle> _vehicles;

        public InventoryManager()
        {
            _vehicles = VehicleRepository.Load();
        }

        public void AddVehicle(Vehicle vehicle)
        {
            _vehicles.Add(vehicle);
            VehicleRepository.Save(_vehicles);
            Console.WriteLine($"Added {vehicle.Brand} {vehicle.Model} to inventory.");
        }

        public void DisplayAll()
        {
            _vehicles.ForEach(v => Console.WriteLine($"[{v.GetType().Name}] {v.Brand} {v.Model} ({v.Year})"));
        }

        public IEnumerable<Vehicle> Search(string? brand = null, string? model = null, int? year = null)
        {
            IEnumerable<Vehicle> query = _vehicles;

            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(v => v.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(model))
                query = query.Where(v => v.Model.Equals(model, StringComparison.OrdinalIgnoreCase));

            if (year.HasValue)
                query = query.Where(v => v.Year == year.Value);

            return query;
        }

        public IEnumerable<Vehicle> GetSortedByYear()
            => _vehicles.OrderByDescending(v => v.Year);

        public IEnumerable<IGrouping<string, Vehicle>> GroupByBrand()
            => _vehicles.GroupBy(v => v.Brand);

        public IEnumerable<Vehicle> GetPage(IEnumerable<Vehicle> source, int pageNumber, int pageSize)
            => source.Skip((pageNumber - 1) * pageSize).Take(pageSize);

        public int GetTotalCount()
            => _vehicles.Count();

        public bool HasVehicles()
            => _vehicles.Any();
    }
}
