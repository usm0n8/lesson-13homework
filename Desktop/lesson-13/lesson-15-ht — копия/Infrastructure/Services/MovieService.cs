using System;
using System.Data;
using System.Runtime.ConstrainedExecution;
using Domain.Model;
using Npgsql;

namespace Infrastructure.Services;

public class MovieService : IMovieService
{
    const string connString = "Server=localhost;Database=Hometask;User Id=postgres;Password=mansur211";
    public void AddMovie(Movie movie)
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

        row["title"] = movie.Tittle;
        row["director"] = movie.Director;
        row["year"] = movie.Year;
        row["duration"] = movie.Duration;
        row["genre"] = movie.Genre;
        row["description"] = movie.Description;

        table.Rows.Add(row);
        adapter.Update(ds);
    }

    public void DeleteMovie(int id)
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

        var rows = table1.Select($"id = {id}");

        if (rows.Length == 0)
        {
            Console.WriteLine("Not found");
            return;
        }

        rows[0].Delete();
        adapter.Update(ds);
    }

    public void GetAllmoves()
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

    public void UpdateMovie(Movie movie)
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

        var rows = table.Select($"id = {movie.Id}");

        if (rows.Length == 0)
        {
            Console.WriteLine("Movie not found");
            return;
        }

        var row = rows[0];

        row["title"] = movie.Tittle;
        row["director"] = movie.Director;
        row["year"] = movie.Year;
        row["duration"] = movie.Duration;
        row["genre"] = movie.Genre;
        row["description"] = movie.Description;

        adapter.Update(ds);
    }

    public void GetMaxDur()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select id, title, duration from movies
                        where duration = (
                            select max(duration) from movies
                        )";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.Fill(ds);

        var table = ds.Tables[0];
        foreach (DataColumn col in table.Columns)
        {
            System.Console.Write($"{col.ColumnName}\t");
        }

        System.Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                System.Console.Write($"{item}\t");
            }
            System.Console.WriteLine();
        }
    }

    // public void GetCountOfTheaters()
    // {
    //     using var conn = new NpgsqlConnection(connString);
    //     conn.Open();

    //     var query = $@"select th.count(*), m.title, 
    //                     from movies m
    //                     join theaters th on ";

    //     var ds = new DataSet();
    //     var adapter = new NpgsqlDataAdapter(query, conn);
    //     adapter.Fill(ds);
    // }

    public void GetSession()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select th.name, count(*) as total
                        from theaters th
                        join screenings as sc on sc.theater_id = th.id
                        group by th.name
                        having count(*) > 5";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.Fill(ds);

        var table = ds.Tables[0];
        foreach (DataColumn col in table.Columns)
        {
            System.Console.Write($"{col.ColumnName}\t");
        }

        System.Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                System.Console.Write($"{item}\t");
            }
            System.Console.WriteLine();
        }
    }

    public void GetSumOfTicket()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select m.title, sum(sc.ticket_price) as total from movies m
                        join screenings sc on sc.movie_id = m.id
                        group by m.title
                        order by total";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.Fill(ds);

        var table = ds.Tables[0];
        foreach (DataColumn col in table.Columns)
        {
            System.Console.Write($"{col.ColumnName}\t");
        }

        System.Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                System.Console.Write($"{item}\t");
            }
            System.Console.WriteLine();
        }
    }

    public void GetScreeningsOverAvg()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select * from screenings
                        where ticket_price > (
	                        select avg(ticket_price) from screenings
                        ) ";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.Fill(ds);

        var table = ds.Tables[0];
        foreach (DataColumn col in table.Columns)
        {
            System.Console.Write($"{col.ColumnName}\t");
        }

        System.Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                System.Console.Write($"{item}\t");
            }
            System.Console.WriteLine();
        }
    }

    public void GetCountofTickets()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $@"select sc.id, m.title, count(t.id)
                        from screenings sc
                        join movies m on m.id = sc.movie_id
                        join tickets t on t.id = sc.id
                        group by sc.id, m.title";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(query, conn);
        adapter.Fill(ds);

        var table = ds.Tables[0];
        foreach (DataColumn col in table.Columns)
        {
            System.Console.Write($"{col.ColumnName}\t");
        }

        System.Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                System.Console.Write($"{item}\t");
            }
            System.Console.WriteLine();
        }
    }

    public void GetAvgPrice()
    {
        using var connection = new NpgsqlConnection(connString);
        connection.Open();
        var sql = $@"select th.name, round(avg(t.price),2)
        from theaters th
        join screenings s on s.theater_id = th.id
        join tickets t on t.screening_id = s.id
        group by th.name";
        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        DataTable table = ds.Tables[0];
        foreach (DataColumn item in table.Columns)
        {
            Console.Write($"{item.ColumnName}\t");
        }
        Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                Console.Write($"{item}\t");
            }
            Console.WriteLine();
        }
    }

    public void GetMovieOverAvgDur()
    {
        using var connection = new NpgsqlConnection(connString);
        connection.Open();
        var sql = $@"select * from movies
                    where duration > (
                        select avg(duration) from movies
                    )";
        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        DataTable table = ds.Tables[0];
        foreach (DataColumn item in table.Columns)
        {
            Console.Write($"{item.ColumnName}\t");
        }
        Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                Console.Write($"{item}\t");
            }
            Console.WriteLine();
        }
    }

    public void GetTheaterByMovie(string title)
    {
        using var connection = new NpgsqlConnection(connString);
        connection.Open();
        var sql = $@"select th.name
                    from theaters th
                    where th.id in (
                        select sc.theater_id
                        from screenings sc
                        join movies m on sc.movie_id = m.id
                        where m.title like @title
                    )";
        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.SelectCommand.Parameters.AddWithValue("@title", $"%{title}%");
        adapter.Fill(ds);

        DataTable table = ds.Tables[0];
        foreach (DataColumn item in table.Columns)
        {
            Console.Write($"{item.ColumnName}\t");
        }
        Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                Console.Write($"{item}\t");
            }
            Console.WriteLine();
        }
    }

    public void GetCountOfScree()
    {
        using var connection = new NpgsqlConnection(connString);
        connection.Open();
        var sql = $@"select th.name, count(sc.*)
                    from theaters th
                    join screenings sc on sc.theater_id = th.id
                    group by th.name";
        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        DataTable table = ds.Tables[0];
        foreach (DataColumn item in table.Columns)
        {
            Console.Write($"{item.ColumnName}\t");
        }
        Console.WriteLine();

        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                Console.Write($"{item}\t");
            }
            Console.WriteLine();
        }
    }

    public void GetAvgMovieTicket()
    {
        using var connection = new NpgsqlConnection(connString);
        connection.Open();
        var sql = @"select m.title, round(avg(t.price),2)
        from movies m
        join screenings s on s.movie_id = m.id
        join tickets t on t.screening_id=s.id
        group by m.title";
        var command = new NpgsqlCommand(sql, connection);
        var reader = command.ExecuteReader();
        System.Console.WriteLine($"Movie Title\tAvg Price");
        while (reader.Read())
        {
            System.Console.WriteLine($"{reader.GetString(0)}\t{reader.GetDecimal(1)}");
        }
    }

    public void GetTicketByMovie()
    {
        using var connection = new NpgsqlConnection(connString);
        connection.Open();
        var sql = @"select t.id, m.title, th.name,t.seat_number,t.customer_name,t.price
            from movies m
            join screenings s on s.movie_id = m.id
            join tickets t on t.screening_id=s.id
            join theaters th on th.id = s.theater_id";
        var command = new NpgsqlCommand(sql, connection);
        var reader = command.ExecuteReader();
        System.Console.WriteLine("Ticket ID\tMovie Title\tTheater Name\tSeat\tCustomer\tPrice");
        while (reader.Read())
        {
            System.Console.WriteLine($"{reader.GetInt32(0)}\t{reader.GetString(1)}\t{reader.GetString(2)}\t{reader.GetString(3)}\t{reader.GetString(4)}\t{reader.GetDecimal(5)}");
        }
    }

    public void GetMoviesInyear()
    {
        using var connection = new NpgsqlConnection(connString);
        connection.Open();

        var sql = "select title, year from movies where year in (1994, 1999)";

        var command = new NpgsqlCommand(sql, connection);
        var reader = command.ExecuteReader();

        Console.WriteLine("Title\tYear");
        Console.WriteLine();

        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetString(0)}\t{reader.GetInt32(1)}");
        }
    }

    public void GetScreeningsByFreeSeats(int a)
    {
        using var connection = new NpgsqlConnection(connString);
        connection.Open();

        var sql = @"select s.id, m.title, s.available_seats, s.screeningtime
                from screenings s
                join movies m on s.movie_id = m.id
                where s.available_seats > @a";

        var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@a", a);
        var reader = command.ExecuteReader();

        Console.WriteLine("ID\tMovie\tFree Seats\tScreening Time");
        Console.WriteLine();

        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetInt32(0)}\t{reader.GetString(1)}\t{reader.GetInt32(2)}\t{reader.GetDateTime(3)}");
        }
    }
}

