namespace BankPaymentAPI.Services.Interfaces
{
    public interface IAccountService
    {
        Task<decimal> GetBalance(int userId, string currencyCode);
    }
}
