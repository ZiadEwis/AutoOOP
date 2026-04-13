using AutoOOP.Models;
using AutoOOP.Services;

namespace AutoOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Initializing Inventory Manager (Loading from JSON)...");
            var manager = new InventoryManager();

            if (!manager.HasVehicles())
            {
                Console.WriteLine("No existing data. Seeding initial data...");
                manager.AddVehicle(new Car("C1", "Toyota", "Corolla", 2021, 4));
                manager.AddVehicle(new Truck("T1", "Ford", "F-150", 2020, 2500.5));
                manager.AddVehicle(new Car("C2", "Honda", "Civic", 2022, 4));
                manager.AddVehicle(new Truck("T2", "Volvo", "VNL", 2019, 15000));
            }

            Console.WriteLine("\n--- Display All ---");
            manager.DisplayAll();

            Console.WriteLine("\n--- Advanced Filtering (Brand: Ford) ---");
            var filtered = manager.Search(brand: "Ford");
            foreach (var v in filtered) Console.WriteLine($"{v.Brand} {v.Model}");

            Console.WriteLine("\n--- Grouping by Brand ---");
            var groups = manager.GroupByBrand();
            foreach (var group in groups)
            {
                Console.WriteLine($"Brand: {group.Key} (Count: {group.Count()})");
            }

            Console.WriteLine("\n--- Pagination (Page 1, Size 2) ---");
            var sorted = manager.GetSortedByYear();
            var page1 = manager.GetPage(sorted, pageNumber: 1, pageSize: 2);
            foreach (var v in page1) Console.WriteLine($"{v.Brand} {v.Model} ({v.Year})");

            Console.WriteLine("\n--- Polymorphism & Interface Check ---");
            var firstVehicle = manager.Search().First();
            firstVehicle.StartEngine();
            firstVehicle.Drive();
            firstVehicle.StopEngine();
        }
    }
}
