using System;

namespace lesson_13;

public class PassengerCar : Auto
{
    public PassengerCar(string brand, string model, int horsepower, int topspeed, int madeyear) : base(brand, model,horsepower, topspeed, madeyear){}
    public void AddPassenger()
    {
        if(Passengers >= 6)
        {
            System.Console.WriteLine("Car is full");
            return;
        }
        Passengers++;
    }
}
