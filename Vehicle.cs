
using System;

public abstract class Vehicle
{
    public string FactoryName { get; set; }
    public string Model { get; set; }
    public string Color { get; set; }
    public double DriveTime { get; set; } 
    public double DrivePath { get; set; } 

    public double AverageSpeed()
    {
        if (DriveTime <= 0)
            return 0;

        return DrivePath / DriveTime;
    }

    public virtual void GetInfo()
    {
        Console.WriteLine($"Factory: {FactoryName}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Color: {Color}");
        Console.WriteLine($"Drive Time (hrs): {DriveTime}");
        Console.WriteLine($"Drive Path (km): {DrivePath}");
        Console.WriteLine($"Average Speed: {AverageSpeed()} km/h");
    }

    public override string ToString()
    {
        return $"{FactoryName} {Model}";
    }

    public abstract void DefineNatureHarmness();
}
