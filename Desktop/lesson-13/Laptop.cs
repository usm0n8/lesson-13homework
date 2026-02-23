using System;

namespace lesson_13;

public class Laptop : Computer
{
    public float Weight { get; set; }
    public Laptop(int ram, int storage, string keyboard, float weight) : base(ram, storage, keyboard)
    {
        Weight = weight;
    }
    public float CheckWeight()
    {
        return Weight;
    }
}
