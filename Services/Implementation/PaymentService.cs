using BankPaymentAPI.Data;
using BankPaymentAPI.Repositories.interfaces;
using BankPaymentAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using BankPaymentAPI.Models;

namespace BankPaymentAPI.Services.Implementation
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;
        private readonly IAccountRepository _accountRepository;
        private readonly ICurrencyService _currencyService;

        public PaymentService(
            AppDbContext context,
            IAccountRepository accountRepository,
            ICurrencyService currencyService)
        {
            _context = context;
            _accountRepository = accountRepository;
            _currencyService = currencyService;
        }

        public async Task<bool> Transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var from = await _accountRepository.GetByIdAsync(fromAccountId);
                var to = await _accountRepository.GetByIdAsync(toAccountId);

                if (from == null || to == null)
                    throw new Exception("Account not found");

                if (from.Balance < amount)
                    throw new Exception("Insufficient funds");

                decimal finalAmount = amount;

                // Конвертация
                if (from.CurrencyId != to.CurrencyId)
                {
                    var fromCurrency = from.CurrencyId == 1 ? "USD" : "TJS";
                    var toCurrency = to.CurrencyId == 1 ? "USD" : "TJS";

                    var rate = await _currencyService.GetRate(fromCurrency, toCurrency);
                    finalAmount = amount * rate;
                    Console.WriteLine($"RATE: {rate}");
                }

                from.Balance -= amount;
                to.Balance += finalAmount;

                await _accountRepository.UpdateAsync(from);
                await _accountRepository.UpdateAsync(to);

                var payment = new Payment
                {
                    FromAccountId = fromAccountId,
                    ToAccountId = toAccountId,
                    Amount = amount,
                    ConvertedAmount = finalAmount,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.Payments.AddAsync(payment);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
