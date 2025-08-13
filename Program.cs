
using System;

class Program
{
    static void Main()
    {
        Vehicle[] vehicles = new Vehicle[]
        {
            new Car
            {
                FactoryName = "Tesla",
                Model = "Model S",
                Color = "Red",
                DriveTime = 2,
                DrivePath = 150,
                DoorCount = 4,
                IsElectricCar = true
            },
            new Car
            {
                FactoryName = "Toyota",
                Model = "Corolla",
                Color = "White",
                DriveTime = 3,
                DrivePath = 180,
                DoorCount = 4,
                IsElectricCar = false
            },
            new Bicycle
            {
                FactoryName = "Kia",
                Model = "Rio",
                Color = "Blue",
                DriveTime = 1.5,
                DrivePath = 30,
                Type = "City"
            }
        };

        foreach (var vehicle in vehicles)
        {
            Console.WriteLine("======== Vehicle Info ========");
            Console.WriteLine(vehicle.ToString());
            vehicle.GetInfo();
            vehicle.DefineNatureHarmness();
            Console.WriteLine();
        }
    }
}
