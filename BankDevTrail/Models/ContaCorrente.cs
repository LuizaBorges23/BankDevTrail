namespace BankDevTrail.Models
{
    public class ContaCorrente : Account
    {
        public ContaCorrente(string numero, Guid clientId)
        {
            Numero = numero;
            ClientId = clientId;
            Type = Domain.Enums.AccountType.ContaCorrente;
            Balance = 0;
        }
    }
}