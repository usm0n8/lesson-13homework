using System;

namespace lesson_13;

public class Auto : Transport
{
    public int Passengers = 1;
    public Auto(string brand, string model, int horsepower, int topspeed, int madeyear) : base(brand, model,horsepower, topspeed, madeyear){}
    public void GetInfo()
    {
        System.Console.WriteLine(Brand, Model, HorsePower, TopSpeed, MadeYear);
    }
}
