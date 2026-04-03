namespace BankPaymentAPI.Services.Interfaces
{
    public interface ICurrencyService
    {
        Task<decimal> GetRate(string from, string to);
    }
}
