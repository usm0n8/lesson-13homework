using System;
using System.Windows.Markup;
using Npgsql;

namespace lesson_14;

public class CustomerServices
{
    public void AddCustomer(Customers customers)
    {
        const string connectionString = "Server=localhost;Database=exam-2;User Id=postgres;Password=mansur211";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var insert = @$"insert into customers(fullname, phone)
        values('{customers.FullName}', '{customers.Phone}')";

        var command = new NpgsqlCommand(insert, connection);
        command.ExecuteNonQuery();
    }

    public List<Customers> GetAllCustomers()
    {
        List<Customers> customers = [];
        const string connectionString = "Server=localhost;Database=exam-2;User Id=postgres;Password=mansur211";

        var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var select = "Select * from customers";

        using var command = new NpgsqlCommand(select, conn);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var custom = new Customers
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = reader.GetString(2)
            };
            customers.Add(custom);
        }
        return customers;
    }

    public void DeleteStudent(int id)
    {
        const string connectionString = "Server=localhost;Database=exam-2;User Id=postgres;Password=mansur211";

        var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var query = $"Delete from customers where id = {id}";
        using var command = new NpgsqlCommand(query, conn); 
    }

    public void UpdateStudent(Customers customer)
    {
        const string connectionString = "Server=localhost;Database=exam-2;User Id=postgres;Password=mansur211";

        var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var query = @$"Update customers 
                    set fullname = {customer.FullName}, 
                    phone = {customer.Phone}
                    where id = {customer.Id}";
        using var command = new NpgsqlCommand(query, conn);
    }
}
