using System;
using System.Data;
using System.Data.Common;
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

        var query = "select * from tickets";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
        var cb = new NpgsqlCommandBuilder(adapter);
        adapter.Fill(ds);

        DataTable table = ds.Tables[0];
        DataRow row = table.NewRow();

        row["screening_id"] = ticket.ScreeningId;
        row["customer_name"] = ticket.CustomerName;
        row["seat_number"] = ticket.SeatNumber;
        row["price"] = ticket.Price;

        table.Rows.Add(row);
        adapter.Update(ds);
    }

    public void DeleteTicket(Ticket ticket)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"delete from tickets
                    where id = @id";
        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
        var cb = new NpgsqlCommandBuilder(adapter);
        adapter.Fill(ds);

        DataTable table = ds.Tables[0];
        DataRow row = table.NewRow();

        var table1 = ds.Tables[0];

        var rows = table1.Select($"id = {ticket.Id}");

        if (rows.Length == 0)
        {
            Console.WriteLine("Not found");
            return;
        }

        rows[0].Delete();
        adapter.Update(ds);
    }

    public void GetTickets()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"select * from tickets";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.Fill(ds);

        DataTable table = ds.Tables[0];

        foreach (DataColumn item in table.Columns)
        {
            System.Console.Write($"{item.ColumnName}\t");
        }

        System.Console.WriteLine();

        foreach (DataRow item in table.Rows)
        {
            foreach (var row in item.ItemArray)
            {
                System.Console.Write($"{row}\t");
            }
            System.Console.WriteLine();
        }
    }

    public void UpdateTicket(Ticket ticket)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "select * from tickets";

        var ds = new DataSet();

        using var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

        using var cb = new NpgsqlCommandBuilder(adapter);

        adapter.Fill(ds);

        var table = ds.Tables[0];

        var rows = table.Select($"id = {ticket.Id}");

        if (rows.Length == 0)
        {
            Console.WriteLine("Movie not found");
            return;
        }

        var row = rows[0];

        row["screening_id"] = ticket.ScreeningId;
        row["customer_name"] = ticket.CustomerName;
        row["seat_number"] = ticket.SeatNumber;
        row["price"] = ticket.Price;

        adapter.Update(ds);
    }
}
