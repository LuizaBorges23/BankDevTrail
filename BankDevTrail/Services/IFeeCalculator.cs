namespace BankDevTrail.Services.Strategies
{
   
    public interface IFeeCalculator
    {
        decimal CalculateFee(decimal amount);
    }
}