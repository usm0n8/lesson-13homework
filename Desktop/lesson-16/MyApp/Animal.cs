using System;

namespace MyApp;

abstract class Animal
{
    public string? Name { get; set; }
    public void SetName(string name)
    {
        Name = name;
    }
    public void GetName()
    {
        System.Console.WriteLine(Name);
    }
    public abstract void Eat();
}
