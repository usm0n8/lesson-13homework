using System;
using Domain.Model;
using Npgsql;

namespace Infrastructure.Services;

public class TheaterService : ITheaterService
{
    const string connString = "Server=localhost;Database=Hometask;User Id=postgres;Password=mansur211";
    public void AddThearter(Theater theater)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"insert into movies(id, name, location, manager, phone, capacity)
                        values(@id, @name, @location, @manager, @phone, @capacity)";

        using var comm = new NpgsqlCommand(query, conn);

        comm.Parameters.AddWithValue("@id", theater.Id);
        comm.Parameters.AddWithValue("@name", theater.Name);
        comm.Parameters.AddWithValue("@location", theater.Location);
        comm.Parameters.AddWithValue("@manager", theater.Manager);
        comm.Parameters.AddWithValue("@phone", theater.Phone);
        comm.Parameters.AddWithValue("@capacity", theater.Capacity);

        var res = comm.ExecuteNonQuery();
        if(res == 0)
        {
            System.Console.WriteLine("Error");
        }
        else
        {
            System.Console.WriteLine("Success");
        }
    }

    public void DeleteTheater(Theater theater)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"delete from movies
                    where id = @id";
        using var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("@id", theater.Id);

        var res = comm.ExecuteNonQuery();
        if(res == 0)
        {
            System.Console.WriteLine("Error");
        }
        else
        {
            System.Console.WriteLine("Success");
        }
    }

    public List<Theater> GetTheaters()
    {
        List<Theater> theaters = [];
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = @"select * from theaters";
        using var comm = new NpgsqlCommand(query, conn);
        var reader = comm.ExecuteReader();
        while (reader.Read())
        {
            var theater = new Theater()
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Location = reader.GetString(2),
                Manager = reader.GetString(3),
                Phone = reader.GetString(4),
                Capacity = reader.GetInt32(5),
            };
            theaters.Add(theater);
        }
        return theaters;
    }

    public void UpadateTheater(Theater theater)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"update theaters
                    set name = @name,
                    location = @location,
                    manager = @manager,
                    phone = @phone,
                    capacity = @capacity
                    where id = @id";
        using var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("@id", theater.Id);
        comm.Parameters.AddWithValue("@name", theater.Name);
        comm.Parameters.AddWithValue("@location", theater.Location);
        comm.Parameters.AddWithValue("@manager", theater.Manager);
        comm.Parameters.AddWithValue("@phone", theater.Phone);
        comm.Parameters.AddWithValue("@capacity", theater.Capacity);

        var res = comm.ExecuteNonQuery();
        if(res == 0)
        {
            System.Console.WriteLine("Error");
        }
        else
        {
            System.Console.WriteLine("Success");
        }
    }
}
