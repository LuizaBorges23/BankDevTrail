using BankDevTrail.Models;
using System.Collections.Generic;

namespace BankDevTrail.Repositories.Interfaces
{
    public interface ITransactionRepository
    {
        void Add(Transaction tx);
        IEnumerable<Transaction> GetByAccountNumero(string numero);
        IEnumerable<Transaction> GetAll();
    }
}
