using Microsoft.EntityFrameworkCore;
using BankPaymentAPI.Data;
using BankPaymentAPI.Models;
using BankPaymentAPI.Repositories.interfaces;


namespace BankPaymentAPI.Repositories.Impementations
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AppDbContext _context;

        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Account> GetAccountAsync(int userId, int currencyId)
        {
            return await _context.Accounts
                .FirstOrDefaultAsync(a => a.UserId == userId && a.CurrencyId == currencyId);
        }

        public async Task UpdateAsync(Account account)
        {
            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();
        }

        public async Task<Account> GetByIdAsync(int id)
        {
            return await _context.Accounts.FindAsync(id);
        }
    }
}
