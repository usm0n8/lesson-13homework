using System;
using System.ComponentModel;
using Domain.model;
using Infrasteucture.Interface;
using Npgsql;

namespace Infrasteucture.Services;

public class ClientServices : IClientService
{
    const string connString = "Server:localhost;Port=5432;Username=postgres;Password=mansur211;Database=clients";

    public void AddClient(Client client)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"insert into clients(full_name, birth_date, email, phone, address, account_number, account_type, balance, branch)
                    values(@fullName, @birthDate, @email, @phone, @addres, @accountNumber, @accountType, @balacne, @branch)";
        
        var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("fullname", client.FullName);
        comm.Parameters.AddWithValue("birthDate", client.BirthDate);
        comm.Parameters.AddWithValue("email", client.Email);
        comm.Parameters.AddWithValue("phone", client.Phone);
        comm.Parameters.AddWithValue("addres", client.Addres);
        comm.Parameters.AddWithValue("accountNumber", client.AccountNumber);
        comm.Parameters.AddWithValue("accountType", client.AccountType);
        comm.Parameters.AddWithValue("balacne", client.Balance);
        comm.Parameters.AddWithValue("branch", client.Branch);

        var res = comm.ExecuteNonQuery();
        if(res == 0)
        {
            System.Console.WriteLine("Error");
        }
        else
        {
            System.Console.WriteLine("Added successfully!");
        }
    }

    public void DeleteClient(int id)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"delete from clients
                    where id = @id";

        var comm = new NpgsqlCommand(query, conn);

        comm.Parameters.AddWithValue("id", id);
        var res = comm.ExecuteNonQuery();
    }

    public List<Client> GetAllClients()
    {
        List<Client> clients = [];

        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "select * from clients";
        var comm = new NpgsqlCommand(query, conn);

        var reader = comm.ExecuteReader();
        while (reader.Read())
        {
            var client = new Client()
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                BirthDate = reader.GetDateTime(2),
                Email = reader.GetString(3),
                Phone = reader.GetString(4),
                Addres = reader.GetString(5),
                AccountNumber = reader.GetString(6),
                AccountType = reader.GetString(7),
                Balance = reader.GetDecimal(8),
                Branch = reader.GetString(9),
                CreatedAt = reader.GetDateTime(10),
                UpdatedAt = reader.GetDateTime(11)
            };
            clients.Add(client);
        }
        return clients;
    }

    public decimal GetAverageBalance()
    {
        return 0;
    }

    public Client GetClientById(int id)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"select * from clients
                    where id = @id";
        using var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("id", id);
        using var reader = comm.ExecuteReader();

        while (reader.Read())
        {
            var client = new Client()
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                BirthDate = reader.GetDateTime(2),
                Email = reader.GetString(3),
                Phone = reader.GetString(4),
                Addres = reader.GetString(5),
                AccountNumber = reader.GetString(6),
                AccountType = reader.GetString(7),
                Balance = reader.GetDecimal(8),
                Branch = reader.GetString(9),
                CreatedAt = reader.GetDateTime(10),
                UpdatedAt = reader.GetDateTime(11)
            };
            return client;
        }
        return null;
    }

    public int GetClientCount()
    {
        throw new NotImplementedException();
    }

    public Client GetRichestClient()
    {
        throw new NotImplementedException();
    }

    public void UpdateClient(Client client)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"update clients
                    set full_name = @fullName, birth_date = @birthDate, email = @email, phone = @phone, address = @addres, account_number = @accountNumber, account_type = @accountType, balance = @balacne, branch = @branch
                    where id = @id";
        using var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("fullName", client.FullName);
        comm.Parameters.AddWithValue("birthDate", client.BirthDate);
        comm.Parameters.AddWithValue("email", client.Email);
        comm.Parameters.AddWithValue("phone", client.Phone);
        comm.Parameters.AddWithValue("addres", client.Addres);
        comm.Parameters.AddWithValue("accountNumber", client.AccountNumber);
        comm.Parameters.AddWithValue("accountType", client.AccountType);
        comm.Parameters.AddWithValue("balance", client.Balance);
        comm.Parameters.AddWithValue("branch", client.Branch);
        comm.Parameters.AddWithValue("id", client.Id);
        comm.ExecuteNonQuery();
    }
}
