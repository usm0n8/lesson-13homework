using System;
using Domain.Model;
using Npgsql;

namespace Infrastructure.Services;

public class TicketService : ITicketService
{
    const string connString = "Server=localhost;Database=Hometask;User Id=postgres;Password=mansur211";
    public void AddTicket(Ticket ticket)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"insert into movies(id, screening_id, customer_name, seat_number, price)
                        values(@id, @screening_id, @customer_name, @seat_number, @price)";

        using var comm = new NpgsqlCommand(query, conn);

        comm.Parameters.AddWithValue("@id", ticket.Id);
        comm.Parameters.AddWithValue("@screening_id", ticket.ScreeningId);
        comm.Parameters.AddWithValue("@customer_name", ticket.CustomerName);
        comm.Parameters.AddWithValue("@seat_number", ticket.SeatNumber);
        comm.Parameters.AddWithValue("@price", ticket.Price);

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

    public void DeleteTicket(Ticket ticket)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"delete from tickets
                    where id = @id";
        using var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("@id", ticket.Id);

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

    public List<Ticket> GetTickets()
    {
        List<Ticket> theaters = [];
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = @"select * from tickets";
        using var comm = new NpgsqlCommand(query, conn);
        var reader = comm.ExecuteReader();
        while (reader.Read())
        {
            var ticket = new Ticket()
            {
                Id = reader.GetInt32(0),
                ScreeningId = reader.GetInt32(1),
                CustomerName = reader.GetString(2),
                SeatNumber = reader.GetString(3),
                Price = reader.GetDecimal(4),
            };
            theaters.Add(ticket);
        }
        return theaters;
    }

    public void UpdateTicket(Ticket ticket)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"update tickets
                    set screening_id = @screening_id,
                    customer_name = @customer_name,
                    seat_number = @seat_number,
                    price = @price,
                    where id = @id";
        using var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("@id", ticket.Id);
        comm.Parameters.AddWithValue("@screening_id", ticket.ScreeningId);
        comm.Parameters.AddWithValue("@customer_name", ticket.CustomerName);
        comm.Parameters.AddWithValue("@seat_number", ticket.SeatNumber);
        comm.Parameters.AddWithValue("@price", ticket.Price);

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
