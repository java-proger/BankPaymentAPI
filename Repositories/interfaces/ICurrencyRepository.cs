using BankPaymentAPI.Models;

namespace BankPaymentAPI.Repositories.interfaces
{
    public interface ICurrencyRepository
    {
        Task<Currency> GetByCodeAsync(string code);
    }
}
