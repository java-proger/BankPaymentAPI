using BankPaymentAPI.Models;

namespace BankPaymentAPI.Repositories.interfaces
{
    public interface IAccountRepository
    {
        Task<Account> GetAccountAsync(int userId, int currencyId);
        Task UpdateAsync(Account account);
        Task<Account> GetByIdAsync(int id);
    }
}
