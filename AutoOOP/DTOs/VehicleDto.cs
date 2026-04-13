using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace AutoOOP.DTOs
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$Type")]
    [JsonDerivedType(typeof(CarDto), "Car")]
    [JsonDerivedType(typeof(TruckDto), "Truck")]
    public abstract class VehicleDto
    {
        public string Id { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
    }

    public class CarDto : VehicleDto
    {
        public int DoorCount { get; set; }
    }

    public class TruckDto : VehicleDto
    {
        public double CargoCapacity { get; set; }
    }
}
