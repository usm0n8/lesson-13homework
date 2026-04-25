using System;

namespace lesson_13;

public class Shop
{
    List<Product> products = [];
    int id = 0;
    public void AddProduct(Product product)
    {
        if (product.Name == "" || product.Name == " ")
        {
            System.Console.WriteLine("Enter name of product!");
            return;
        }
        else
        {
            id++;
            product.Id = id;
            products.Add(product);
        }
    }
    public void DeleteProduct(int id)
    {
        foreach (var item in products)
        {
            if (item.Id == id)
            {
                products.Remove(item);
                return;
            }
        }
    }
    public List<Product> GetInfo()
    {
        return products;
    }
}
