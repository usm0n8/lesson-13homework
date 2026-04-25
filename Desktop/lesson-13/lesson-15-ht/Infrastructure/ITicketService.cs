using System;
using Domain.Model;

namespace Infrastructure;

public interface ITicketService
{
    public void AddTicket(Ticket ticket);
    public void DeleteTicket(Ticket ticket);
    public void UpdateTicket(Ticket ticket);
    public List<Ticket> GetTickets();
}
