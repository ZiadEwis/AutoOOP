using AutoOOP.Models;
using AutoOOP.Services;

namespace AutoOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InventoryManager manager = new InventoryManager();

            Car myCar = new Car("C01", "Toyota", "Corolla", 2023, 4);
            Truck myTruck = new Truck("T01", "Ford", "F-150", 2022, 1000);

            manager.AddVehicle(myCar);
            manager.AddVehicle(myTruck);

            Console.WriteLine("Vehicle Inventory:");
            manager.DisplayAll();
        }
    }
}
