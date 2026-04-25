using System;

namespace lesson_14;

public abstract class Order
{
    protected List<Product> products = [];
    public void AddProduct(Product product)
    {
        products.Add(product);
    }

    public abstract decimal CalculateTotal();
    public virtual decimal ApplyDiscount(decimal total)
    {
        if(total > 100)
        {
            return total - (total * 0.1m);
        }
        else
        {
            return total;
        }
    }
    public abstract void GetInfo();
    
}
