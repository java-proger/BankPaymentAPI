using BankPaymentAPI.Data;
using BankPaymentAPI.Models;
using BankPaymentAPI.Repositories.interfaces;

namespace BankPaymentAPI.Repositories.Impementations
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
