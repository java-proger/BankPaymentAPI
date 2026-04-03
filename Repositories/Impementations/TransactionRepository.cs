using BankPaymentAPI.Models;
using BankPaymentAPI.Data;
using BankPaymentAPI.Repositories.interfaces;

namespace BankPaymentAPI.Repositories.Impementations
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;

        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
