using System;
using System.Collections.Generic;

namespace Task1;

class Program
{
    public static void Main(string[] args)
    {
        List<Vehicle> vehicles = new List<Vehicle>();
        vehicles.Add(new Vehicle("Scania", "Bus", 2016, 1700000.00m));
        vehicles.Add(new Car("Ford", "Expedition", 2025, 995000.00m, 4, FuelType.Electric));
        vehicles.Add(new Truck("Mercedes", "Low", 2010, 2199999.99m, 60, 6));
        vehicles.Add(new Motorcycle("Honda", "CBR 1000RR", 2017, 650000.00m, 400, true));
        vehicles.Add(new Motorcycle("Honda", "CBR 900RR", 2014, 450000.00m, 340, false));
        
        Console.WriteLine("=== Інформація про транспортні засоби ===\n");
        // тут так можна робити, оскільки треба лише посилання
        Vehicle fastest = vehicles[0];
        decimal totalTax = 0.0m;
        foreach (Vehicle e in vehicles)
        {
            totalTax += e.CalculateTax();
            if (e.GetMaxSpeed() > fastest.GetMaxSpeed()) fastest = e;
            e.DisplayInfo();
            Console.WriteLine();
        }

        Console.WriteLine($"Загальна сума податків: {totalTax:F2} грн");
        Console.WriteLine($"Найшвидший транспорт: {fastest.Brand} {fastest.Model} ({fastest.GetMaxSpeed()} км/год)");
    }
}