using System;

namespace Domain.Model;

public class Movie
{
    public int Id { get; set; }
    public string? Tittle { get; set; }
    public string? Director { get; set; }
    public int Year { get; set; }
    public decimal Duration { get; set; }
    public string? Genre { get; set; }
    public string? Description { get; set; }
}
