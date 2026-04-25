using System;
using Domain.Model;

namespace Infrastructure;

public interface IScreeningService
{
    public void AddScreening(Screening screening);
    public void DeleteScreening(int id);
    public void UpdateScreening(Screening screening);
    public List<Screening> GetScreenings();
}
