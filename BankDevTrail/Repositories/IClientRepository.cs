using BankDevTrail.Models;
using System;
using System.Collections.Generic;

namespace BankDevTrail.Repositories.Interfaces
{
    public interface IClientRepository
    {
        void Add(Client client);
        Client? GetById(Guid id);
        Client? GetByCpf(string cpf);
        IEnumerable<Client> GetAll();
    }
}
