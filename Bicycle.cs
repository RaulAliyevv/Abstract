
using System;

public class Bicycle : Vehicle
{
    public string Type { get; set; } 

    public override void GetInfo()
    {
        base.GetInfo();
        Console.WriteLine($"Bicycle Type: {Type}");
    }

    public override void DefineNatureHarmness()
    {
        Console.WriteLine("Nature Harmness: None");
    }
}
