using System;

namespace lesson_13;

public class Transport
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int HorsePower { get; set; }
    public int TopSpeed { get; set; }
    public int MadeYear { get; set; }
    public Transport(string brand, string model, int horsepower, int topspeed, int madeyear)
    {
        Brand = brand;
        Model = model;
        HorsePower = horsepower;
        TopSpeed = topspeed;
        MadeYear = madeyear;
    }
}
