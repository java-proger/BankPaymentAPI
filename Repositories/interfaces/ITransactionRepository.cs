using BankPaymentAPI.Models;

namespace BankPaymentAPI.Repositories.interfaces
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction);
        Task SaveAsync();
    }
}
