namespace BankPaymentAPI.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }

        public decimal Amount { get; set; }
        public decimal ConvertedAmount { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
