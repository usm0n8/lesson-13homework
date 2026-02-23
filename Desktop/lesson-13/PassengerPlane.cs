using System;

namespace lesson_13;

public class PassengerPlane : Plane
{
    public int MaxPassengers { get; set; }
    public PassengerPlane(string brand, string model, int horsepower, int topspeed, int madeyear) : base(brand, model,horsepower, topspeed, madeyear){}
    public void SetMaxPassengers(int passenger)
    {
        MaxPassengers = passenger;
    }
    public void AddPassengers(int passenger)
    {
        if(Passengers + passenger > MaxPassengers)
        {
            System.Console.WriteLine("Plane is full!");
            return;
        }
        Passengers++;
    }

}
