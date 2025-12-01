using BankDevTrail.Data;
using BankDevTrail.Models;
using BankDevTrail.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankDevTrail.Repositories.EF
{
    public class ClientRepositoryEF : IClientRepository
    {
        private readonly AppDbContext _db;
        public ClientRepositoryEF(AppDbContext db) => _db = db;

        public void Add(Client client)
        {
            if (_db.Clients.Any(c => c.Cpf == client.Cpf))
                throw new InvalidOperationException("CPF já cadastrado.");
            _db.Clients.Add(client);
            _db.SaveChanges();
        }

        public IEnumerable<Client> GetAll() => _db.Clients.AsNoTracking().ToList();

        public Client? GetByCpf(string cpf) => _db.Clients.AsNoTracking().FirstOrDefault(c => c.Cpf == cpf);

        public Client? GetById(Guid id) => _db.Clients.Find(id);
    }
}
