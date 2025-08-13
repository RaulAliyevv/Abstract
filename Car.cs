
using System;

public class Car : Vehicle
{
    public int DoorCount { get; set; }
    public bool IsElectricCar { get; set; }

    public override void GetInfo()
    {
        base.GetInfo();
        Console.WriteLine($"Door Count: {DoorCount}");
        Console.WriteLine($"Electric: {(IsElectricCar ? "Yes" : "No")}");
    }

    public override void DefineNatureHarmness()
    {
        if (IsElectricCar)
            Console.WriteLine("Nature Harmness: Low");
        else
            Console.WriteLine("Nature Harmness: High");
    }
}

