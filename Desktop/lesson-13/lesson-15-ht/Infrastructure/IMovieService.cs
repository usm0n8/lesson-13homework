using System;
using Domain.Model;

namespace Infrastructure;

public interface IMovieService
{
    public List<Movie> GetAllmoves();
    public void AddMovie(Movie movie);
    public void DeleteMovie(int id);
    public Movie GetMovieById(int id);
}
