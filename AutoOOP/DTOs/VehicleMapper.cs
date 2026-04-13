using AutoOOP.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoOOP.DTOs
{
    public static class VehicleMapper
    {
        public static VehicleDto ToDto(Vehicle vehicle) => vehicle switch
        {
            Car c => new CarDto { Id = c.Id, Brand = c.Brand, Model = c.Model, Year = c.Year, DoorCount = c.DoorCount },
            Truck t => new TruckDto { Id = t.Id, Brand = t.Brand, Model = t.Model, Year = t.Year, CargoCapacity = t.CargoCapacity },
            _ => throw new NotSupportedException("Vehicle type not supported for DTO mapping.")
        };

        public static Vehicle ToModel(VehicleDto dto) => dto switch
        {
            CarDto c => new Car(c.Id, c.Brand, c.Model, c.Year, c.DoorCount),
            TruckDto t => new Truck(t.Id, t.Brand, t.Model, t.Year, t.CargoCapacity),
            _ => throw new NotSupportedException("DTO type not supported for Model mapping.")
        };
    }
}
