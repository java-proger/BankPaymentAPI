using BankPaymentAPI.Models;

namespace BankPaymentAPI.Repositories.interfaces
{
    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment);
        Task SaveAsync();
    }
}
