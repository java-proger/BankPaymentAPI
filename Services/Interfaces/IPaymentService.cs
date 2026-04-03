using BankPaymentAPI.Models;

namespace BankPaymentAPI.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<bool> Transfer(int fromAccountId, int toAccountId, decimal amount);
    }
}
