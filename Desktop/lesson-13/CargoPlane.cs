using System;

namespace lesson_13;

public class CargoPlane : Plane
{
    public float WeighOfProduct { get; set; }
    float MaxWeight { get; set; }
    public void SetMaxWeight(float weight)
    {
        MaxWeight = weight;
    }
    public float GetMaxWeight()
    {
        return MaxWeight;
    }
    public void AddWeight(float weight)
    {
        if(WeighOfProduct + weight > MaxWeight)
        {
            System.Console.WriteLine("Plane is full!");
            return;
        }
        WeighOfProduct = WeighOfProduct + weight;
    }
    public CargoPlane(string brand, string model, int horsepower, int topspeed, int madeyear) : base(brand, model, horsepower, topspeed, madeyear) {}

}
