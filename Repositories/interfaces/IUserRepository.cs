using BankPaymentAPI.Models;

namespace BankPaymentAPI.Repositories.interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(int id);
        Task<User> GetByEmailAsync(string email);
        Task AddAsync(User user);
        Task SaveAsync();
    }
}
