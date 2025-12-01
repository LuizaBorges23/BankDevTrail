using BankDevTrail.Data;
using BankDevTrail.Models;
using BankDevTrail.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankDevTrail.Repositories.EF
{
    public class AccountRepositoryEF : IAccountRepository
    {
        private readonly AppDbContext _db;

        public AccountRepositoryEF(AppDbContext db)
        {
            _db = db;
        }

        public void Add(Account account)
        {
            if (_db.Accounts.Any(a => a.Numero == account.Numero))
                throw new InvalidOperationException("This account number already exists.");

            _db.Accounts.Add(account);
            _db.SaveChanges();
        }

        public void Update(Account account)
        {
            _db.Accounts.Update(account);
            _db.SaveChanges();
        }

        public Account? GetById(Guid id)
        {
            return _db.Accounts
                .Include(a => a.Client) 
                .FirstOrDefault(a => a.Id == id);
        }

        public Account? GetByNumero(string numero)
        {
            return _db.Accounts
                .Include(a => a.Client)
                .FirstOrDefault(a => a.Numero == numero);
        }

        public IEnumerable<Account> GetByClienteId(Guid clienteId)
        {
            return _db.Accounts
                .AsNoTracking()
                .Where(a => a.ClientId == clienteId) 
                .ToList();
        }

        public IEnumerable<Account> GetAll()
        {
            return _db.Accounts.AsNoTracking().ToList();
        }

        public async Task<object?> GetByNumeroAsync(int v)
        {
            throw new NotImplementedException();
        }
    }
}