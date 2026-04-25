using System;
using Domain.Model;

namespace Infrastructure;

public interface ITheaterService
{
    public List<Theater> GetTheaters();
    public void DeleteTheater(Theater theater);
    public void UpadateTheater(Theater theater);
    public void AddThearter(Theater theater);
}
