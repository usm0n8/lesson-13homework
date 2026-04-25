using System;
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

        var query = @"insert into movies(id, title, director, year, duration, genre, description)
                        values(@id, @title, @director, @year, @duration, @genre, @description)";

        using var comm = new NpgsqlCommand(query, conn);

        comm.Parameters.AddWithValue("@id", movie.Id);
        comm.Parameters.AddWithValue("@title", movie.Tittle);
        comm.Parameters.AddWithValue("@director", movie.Director);
        comm.Parameters.AddWithValue("@year", movie.Year);
        comm.Parameters.AddWithValue("@duration", movie.Duration);
        comm.Parameters.AddWithValue("@genre", movie.Genre);
        comm.Parameters.AddWithValue("@description", movie.Description);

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

    public void DeleteMovie(int id)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"delete from movies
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

    public List<Movie> GetAllmoves()
    {
        List<Movie> movies = [];
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = @"select * from movies";
        using var comm = new NpgsqlCommand(query, conn);
        var reader = comm.ExecuteReader();
        while (reader.Read())
        {
            var movie = new Movie()
            {
                Id = reader.GetInt32(0),
                Tittle = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration = reader.GetDecimal(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            };
            movies.Add(movie);
        }
        return movies;
    }

    public Movie GetMovieById(int id)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = @"select * from movies
                    where id = @id";
        using var comm = new NpgsqlCommand(query, conn);
        comm.Parameters.AddWithValue("@id", id);
        var reader = comm.ExecuteReader();
        var movie = new Movie();
        while (reader.Read())
        {
            var mv = new Movie()
            {
                Id = reader.GetInt32(0),
                Tittle = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration = reader.GetDecimal(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            };
            movie = mv;
        }
        return movie;
    }
}
