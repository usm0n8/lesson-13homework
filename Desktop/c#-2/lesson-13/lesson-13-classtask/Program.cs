using lesson_13;

Car car1 = new("Mercedes", 150000, "cls", 1500);
Car car2 = new("BMW", 120000, "M5F90", 1200);

Phone phone1 = new("iPhone", 12000, "17 pro max", 256);
Phone phone2 = new("Samsung", 15000, "s26 Ultra", 512);

Shop shop = new Shop();

shop.AddProduct(car1);
shop.AddProduct(car2);
shop.AddProduct(phone1);
shop.AddProduct(phone2);

shop.DeleteProduct(2);

var a = shop.GetInfo();
foreach (var item in a)
{
    System.Console.WriteLine(item.Name + " " + item.Price);
}