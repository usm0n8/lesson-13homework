using System;

namespace lesson_13;

public class Car : Product
{
    public string? Model { get; set; }
    public int HorsePower { get; set; }
    public Car(string name, decimal price, string model, int horsePower) : base(name, price)
    {
        Model = model;
        HorsePower = horsePower;
    }
}
