using System;

namespace lesson_14;

public class OnlineOrder : Order
{
    decimal total = 0;
    public override decimal CalculateTotal()
    {
        foreach (var item in products)
        {
            total += item.Quantity * item.Price;
        }
        return total + 5;
    }

    public override decimal ApplyDiscount(decimal total)
    {
        if (total >= 100)
        {
            return total - (total * 0.15m);
        }
        else
        {
            return total;
        }
    }

    public override void GetInfo()
    {
        foreach (var item in products)
        {
            System.Console.WriteLine(item.Name + " " + item.Price + " " + item.Quantity);
        }
        System.Console.WriteLine($"Before sale = {CalculateTotal()}");
        System.Console.WriteLine($"After sale = {ApplyDiscount(total)}");
    }
}
