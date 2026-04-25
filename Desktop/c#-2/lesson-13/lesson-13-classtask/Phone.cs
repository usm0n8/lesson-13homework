using System;

namespace lesson_13;

public class Phone : Product
{
    public string? Model { get; set; }
    public int Memory { get; set; }
    public Phone(string name,  decimal price, string model1, int memory) : base(name, price)
    {
        Model = model1;
        Memory = memory;
    }
}
