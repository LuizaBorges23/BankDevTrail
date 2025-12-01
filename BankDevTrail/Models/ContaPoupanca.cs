using BankDevTrail.Domain.Enums;
using System;

namespace BankDevTrail.Models
{
    public class ContaPoupanca : Account
    {
        
        public ContaPoupanca() { }

        public ContaPoupanca(string numero, Guid clientId)
        {
            Numero = numero;
            ClientId = clientId;
            Type = AccountType.ContaPoupanca;
            Balance = 0;
        }
    }
}