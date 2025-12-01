using BankDevTrail.Data;
using BankDevTrail.Models;
using BankDevTrail.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankDevTrail.Repositories.EF
{
    public class TransactionRepositoryEF : ITransactionRepository
    {
        private readonly AppDbContext _db;
        public TransactionRepositoryEF(AppDbContext db) => _db = db;

        public void Add(Transaction tx)
        {
            _db.Transactions.Add(tx);
            _db.SaveChanges();
        }

        public IEnumerable<Transaction> GetAll()
            => _db.Transactions.AsNoTracking().ToList();

        public IEnumerable<Transaction> GetByAccountNumero(string numero)
        {
            return _db.Transactions
                .AsNoTracking()
                .Where(t => t.RemetenteId == numero || t.DestinatarioId == numero)
                .OrderBy(t => t.Date)
                .ToList();
        }
    }
}

