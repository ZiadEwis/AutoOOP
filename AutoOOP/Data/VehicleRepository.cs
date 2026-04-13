using AutoOOP.DTOs;
using AutoOOP.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace AutoOOP.Data
{
    public static class VehicleRepository
    {
        private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\vehicles.json");
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static void Save(IEnumerable<Vehicle> vehicles)
        {
            List<VehicleDto> dtos = vehicles.Select(VehicleMapper.ToDto).ToList();
            String json = JsonSerializer.Serialize(dtos, options);
            File.WriteAllText(FilePath, json);
        }

        public static List<Vehicle> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Vehicle>();

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Vehicle>();

            var dtos = JsonSerializer.Deserialize<List<VehicleDto>>(json, options);

            if (dtos == null) return new List<Vehicle>();

            return dtos.Select(VehicleMapper.ToModel).ToList();
        }
    }
}
