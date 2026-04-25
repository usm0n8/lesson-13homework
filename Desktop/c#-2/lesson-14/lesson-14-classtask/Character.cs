using System;

namespace lesson_14;

public abstract class Character
{
    public string? Name { get; set; }
    public double Health { get; set; }
    public double Damage { get; set; }
    public abstract void Attack(Character character);
    public virtual void Defend(double demage)
    {
        Health -= demage * 0.8;
    }
    public bool IsAlive()
    {
        if(Health > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}
