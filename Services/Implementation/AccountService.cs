using BankPaymentAPI.Repositories.interfaces;
using BankPaymentAPI.Services.Interfaces;

namespace BankPaymentAPI.Services.Implementation
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICurrencyRepository _currencyRepository;

        public AccountService(
            IAccountRepository accountRepository,
            ICurrencyRepository currencyRepository)
        {
            _accountRepository = accountRepository;
            _currencyRepository = currencyRepository;
        }

        public async Task<decimal> GetBalance(int userId, string currencyCode)
        {
            var currency = await _currencyRepository.GetByCodeAsync(currencyCode);

            if (currency == null)
                throw new Exception("Currency not found");

            var account = await _accountRepository.GetAccountAsync(userId, currency.Id);

            return account?.Balance ?? 0;
        }
    }
}
