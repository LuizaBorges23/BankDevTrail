using BankDevTrail.Domain.Enums;
using BankDevTrail.Enums;
using System;

namespace BankDevTrail.Models
{
    public class Transaction
    {
        public Guid Id { get; private set; }
        public TransactionType Type { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime Date { get; private set; }

        
        public string? RemetenteId { get; private set; }
        public string? DestinatarioId { get; private set; }

    
        protected Transaction() { }

   
        public Transaction(TransactionType type, decimal amount, string? remetenteId, string? destinatarioId = null)
        {
            Id = Guid.NewGuid();
            Type = type;
            Amount = amount;
            Date = DateTime.UtcNow;
            RemetenteId = remetenteId;
            DestinatarioId = destinatarioId;
        }
    }
}