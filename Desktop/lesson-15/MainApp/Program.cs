using Domain.model;
using Infrasteucture.Services;

Client client = new Client
{
    FullName = "Mansur",
    BirthDate = new DateTime(2000, 11, 21),
    Email = "mansur@example.com",
    Phone = "123-456-7890",
    Addres = "123 Main St",
    AccountNumber = "123456789",
    AccountType = "Checking",
    Balance = 1000.00m,
    Branch = "Downtown"
};

Client client1 = new Client
{
    FullName = "Mansur1",
    BirthDate = new DateTime(2000, 11, 21),
    Email = "mansur1@example.com",
    Phone = "123-456-7891",
    Addres = "456 Oak Ave",
    AccountNumber = "987654321",
    AccountType = "Savings",
    Balance = 2000.00m,
    Branch = "Uptown"
};

Client client2 = new Client
{
    FullName = "Mansur2",
    BirthDate = new DateTime(2000, 11, 21),
    Email = "mansur2@example.com",
    Phone = "123-456-7892",
    Addres = "789 Pine Rd",
    AccountNumber = "456789123",
    AccountType = "Checking",
    Balance = 3000.00m,
    Branch = "Midtown"
};

Client client3 = new Client
{
    FullName = "Mansur3",
    BirthDate = new DateTime(2000, 11, 21),
    Email = "mansur3@example.com",
    Phone = "123-456-7893",
    Addres = "101 Elm St",
    AccountNumber = "321654987",
    AccountType = "Savings",
    Balance = 4000.00m,
    Branch = "Downtown"
};

ClientServices clientServices = new ClientServices();
clientServices.AddClient(client);
clientServices.AddClient(client1);
clientServices.AddClient(client2);
clientServices.AddClient(client3);

var a = clientServices.GetAllClients();

foreach (var item in a)
{
    Console.WriteLine(item.FullName);
    System.Console.WriteLine(item.BirthDate);
    System.Console.WriteLine(item.Email);
    System.Console.WriteLine(item.Phone);
    System.Console.WriteLine(item.Addres);
    System.Console.WriteLine(item.AccountNumber);
    System.Console.WriteLine(item.AccountType);
    System.Console.WriteLine(item.Balance);
    System.Console.WriteLine(item.Branch);
}

clientServices.DeleteClient(1);
var b = clientServices.GetAllClients();
foreach (var item in b)
{
    Console.WriteLine(item.FullName);
    System.Console.WriteLine(item.BirthDate);
    System.Console.WriteLine(item.Email);
    System.Console.WriteLine(item.Phone);
    System.Console.WriteLine(item.Addres);
    System.Console.WriteLine(item.AccountNumber);
    System.Console.WriteLine(item.AccountType);
    System.Console.WriteLine(item.Balance);
    System.Console.WriteLine(item.Branch);
}

Client client4 = new Client
{
    Id = 2,
    FullName = "Mansur4",
    BirthDate = new DateTime(2000, 11, 21),
    Email = "mansur4@example.com",
    Phone = "123-456-7894",
    Addres = "101 Maple St",
    AccountNumber = "654987321",
    AccountType = "Checking",
    Balance = 5000.00m,
    Branch = "Uptown"
};
clientServices.UpdateClient(client4);
var c = clientServices.GetAllClients();
foreach (var item in c)
{
    Console.WriteLine(item.FullName);
    System.Console.WriteLine(item.BirthDate);
    System.Console.WriteLine(item.Email);
    System.Console.WriteLine(item.Phone);
    System.Console.WriteLine(item.Addres);
    System.Console.WriteLine(item.AccountNumber);
    System.Console.WriteLine(item.AccountType);
    System.Console.WriteLine(item.Balance);
    System.Console.WriteLine(item.Branch);
}