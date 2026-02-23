using System;

namespace lesson_13;

public class Smartphone : Computer
{
    public Smartphone(int ram, int storage, string keyboard) : base(ram, storage, keyboard){}
    public int NumberOfSelfies { get; set; }
    public void TakeSelfie()
    {
        NumberOfSelfies++;
    }
}
