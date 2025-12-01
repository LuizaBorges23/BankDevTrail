using BankDevTrail.DTOs;
using BankDevTrail.Models;
using System;
using System.Collections.Generic;

namespace BankDevTrail.Services.Interfaces
{
    public interface IBankService
    {
        string Login(string cpf, string senha);
        Client CreateClient(string nome, string cpf, DateTime dataNascimento, string senha);

        Client? GetClientById(Guid id);

        Account OpenAccount(string numero, Guid clienteId, Domain.Enums.AccountType tipo);
        Account? GetAccount(string numero);
        IEnumerable<Account> GetAccountsByClient(Guid clienteId);
        void Deposit(string numero, decimal valor);
        void Withdraw(string numero, decimal valor);
        void Transfer(string remetente, string destinatario, decimal valor, bool aplicarTaxa = true);
        IEnumerable<Transaction> GetAccountStatement(string numero);



    }
}
