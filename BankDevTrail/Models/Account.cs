using BankDevTrail.Domain.Enums;

namespace BankDevTrail.Models
{
    public abstract class Account
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Numero { get; set; } = null!;
        public decimal Balance { get; protected set; }
        public Guid ClientId { get; set; } 
        public Client Client { get; set; } = null!;
        public AccountType Type { get; set; }
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();

        public void Credit(decimal amount) => Balance += amount;

        public virtual void Debit(decimal amount)
        {
            if (Balance < amount) throw new InvalidOperationException("Saldo insuficiente.");
            Balance -= amount;
        }

       
    }
}