using System;
using System.Data;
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

        var query = "select * from theaters";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
        var cb = new NpgsqlCommandBuilder(adapter);
        adapter.Fill(ds);

        DataTable table = ds.Tables[0];
        DataRow row = table.NewRow();

        row["name"] = theater.Name;
        row["location"] = theater.Location;
        row["manager"] = theater.Manager;
        row["phone"] = theater.Phone;
        row["capacity"] = theater.Capacity;

        table.Rows.Add(row);
        adapter.Update(ds);
    }

    public void DeleteTheater(Theater theater)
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

        var rows = table1.Select($"id = {theater.Id}");

        if (rows.Length == 0)
        {
            Console.WriteLine("Not found");
            return;
        }

        rows[0].Delete();
        adapter.Update(ds);
    }

    public void GetTheaters()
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

    public void UpadateTheater(Theater theater)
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

        var rows = table.Select($"id = {theater.Id}");

        if (rows.Length == 0)
        {
            Console.WriteLine("Movie not found");
            return;
        }

        var row = rows[0];

        row["name"] = theater.Name;
        row["location"] = theater.Location;
        row["manager"] = theater.Manager;
        row["phone"] = theater.Phone;
        row["capacity"] = theater.Capacity;

        adapter.Update(ds);
    }
}
