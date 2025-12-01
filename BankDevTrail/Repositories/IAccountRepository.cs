using BankDevTrail.Models;
using System;
using System.Collections.Generic;

namespace BankDevTrail.Repositories.Interfaces
{
    public interface IAccountRepository
    {
        void Add(Account account);
        void Update(Account account);
        Account? GetById(Guid id); 
        Account? GetByNumero(string numero); 
        IEnumerable<Account> GetByClienteId(Guid clienteId);
        IEnumerable<Account> GetAll();
        Task<object?> GetByNumeroAsync(int v);
    }
}