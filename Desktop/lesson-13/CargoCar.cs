using System;

namespace lesson_13;

public class CargoCar : Auto
{
    public float WeightOfProduct { get; set; }
    public float MaxWeight {get; set;}
    public CargoCar(string brand, string model, int horsepower, int topspeed, int madeyear, float weightproduct, float maxweight) : base(brand, model,horsepower, topspeed, madeyear)
    {
        WeightOfProduct = weightproduct;
        MaxWeight = maxweight;
    }
    public void SetMaxWeight(float maxweight)
    {
        MaxWeight = maxweight;
    }
    public void AddWeight(float weight)
    {
        if(WeightOfProduct + weight > MaxWeight)
        {
            System.Console.WriteLine("Car is full!");
            return;
        }
        WeightOfProduct = WeightOfProduct + weight;
    }
    public void AddPassenger()
    {
        if(Passengers >= 3)
        {
            System.Console.WriteLine("Car is full");
            return;
        }
        Passengers++;
    }
}
