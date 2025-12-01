using System;
using System.Collections.Generic; 

namespace BankDevTrail.Models
{
    public class Client
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = null!;
        public string Cpf { get; set; } = null!;
        public DateTime DataNascimento { get; set; }

        public string Password { get; private set; } = string.Empty;

        public List<Account> Accounts { get; set; } = new List<Account>();

        public Client() { }

        public Client(string nome, string cpf, DateTime dataNascimento, string password)
        {
            Id = Guid.NewGuid(); 
            Nome = nome;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            Password = password;
        }
    }
}