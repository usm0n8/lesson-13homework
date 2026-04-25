using System;
using System.Net.WebSockets;
using Domain.model;

namespace Infrasteucture.Interface;

public interface IClientService
{
    void AddClient(Client client);
    List<Client> GetAllClients();
    Client GetClientById(int id);
    void UpdateClient(Client client);
    void DeleteClient(int id);
    Client GetRichestClient();
    int GetClientCount();
    decimal GetAverageBalance();
    
}