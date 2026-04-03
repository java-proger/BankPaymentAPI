using Microsoft.EntityFrameworkCore;
using BankPaymentAPI.Data;
using BankPaymentAPI.Models;
using BankPaymentAPI.Repositories.interfaces;

namespace BankPaymentAPI.Repositories.Impementations
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly AppDbContext _context;

        public CurrencyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Currency> GetByCodeAsync(string code)
        {
            return await _context.Currencies
                .FirstOrDefaultAsync(c => c.Code == code);
        }
    }
}
