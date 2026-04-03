namespace BankPaymentAPI.Models
{
    public class Account
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int CurrencyId { get; set; }

        public decimal Balance { get; set; }

        public User User { get; set; }

        public Currency Currency { get; set; }
    }
}
