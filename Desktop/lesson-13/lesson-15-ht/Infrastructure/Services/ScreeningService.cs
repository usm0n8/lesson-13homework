using System;
using Domain.Model;
using Npgsql;

namespace Infrastructure.Services;

public class ScreeningService : IScreeningService
{
    const string connString = "Server=localhost;Database=Hometask;User Id=postgres;Password=mansur211";
    public void AddScreening(Screening screening)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"insert into screenings(id, movie_id, theater_id, screening_time, ticket_price, available_seats)
                        values(@id, @movie_id, @theater_id, @screening_time, @ticket_price, @available_seats)";

        using var comm = new NpgsqlCommand(query, conn);

        comm.Parameters.AddWithValue("@id", screening.Id);
        comm.Parameters.AddWithValue("@movie_id", screening.MovieId);
        comm.Parameters.AddWithValue("@theater_id", screening.TheaterId);
        comm.Parameters.AddWithValue("@screening_time", screening.ScreeningTime);
        comm.Parameters.AddWithValue("@ticket_price", screening.TicketPrice);
        comm.Parameters.AddWithValue("@available_seats", screening.AvailableSeats);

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

    public void DeleteScreening(int id)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"delete from screenings
                    where id = @id";
        using var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("@id", id);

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

    public List<Screening> GetScreenings()
    {
        List<Screening> movies = [];
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = @"select * from screenings";
        using var comm = new NpgsqlCommand(query, conn);
        var reader = comm.ExecuteReader();
        while (reader.Read())
        {
            var screening = new Screening()
            {
                Id = reader.GetInt32(0),
                MovieId = reader.GetInt32(1),
                TheaterId = reader.GetInt32(2),
                ScreeningTime = reader.GetDateTime(3),
                TicketPrice = reader.GetDecimal(4),
                AvailableSeats = reader.GetInt32(5),
            };
            movies.Add(screening);
        }
        return movies;
    }

    public void UpdateScreening(Screening screening)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"update screenings
                    set movie_id = @movie_id,
                    theater_id = @theater_id,
                    screening_time = @screening_time,
                    ticket_price = @ticket_price,
                    available_seats = @available_seats
                    where id = @id";
        using var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("@id", screening.Id);
        comm.Parameters.AddWithValue("@movie_id", screening.MovieId);
        comm.Parameters.AddWithValue("@theater_id", screening.TheaterId);
        comm.Parameters.AddWithValue("@screening_time", screening.ScreeningTime);
        comm.Parameters.AddWithValue("@ticket_price", screening.TicketPrice);
        comm.Parameters.AddWithValue("@available_seats", screening.AvailableSeats);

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
