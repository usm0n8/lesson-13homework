using System;

namespace lesson_13;

public class Plane : Transport
{
    public int Passengers = 4;
    public Plane(string brand, string model, int horsepower, int topspeed, int madeyear) : base(brand, model,horsepower, topspeed, madeyear){}
    public void GetInfo()
    {
        System.Console.WriteLine(Brand, Model, HorsePower, TopSpeed, MadeYear);
    }   

}
