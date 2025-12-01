namespace BankDevTrail.Services.Strategies
{
    public class StandardFeeCalculator : IFeeCalculator
    {
        public decimal CalculateFee(decimal amount)
        {
            
            return amount * 0.005m;
        }
    }
}
