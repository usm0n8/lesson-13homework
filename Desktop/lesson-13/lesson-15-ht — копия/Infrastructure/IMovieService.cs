using System;
using Domain.Model;

namespace Infrastructure;

public interface IMovieService
{
    public void GetAllmoves();
    public void AddMovie(Movie movie);
    public void DeleteMovie(int id);
    public void UpdateMovie(Movie movie);
}
