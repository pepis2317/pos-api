namespace pos_api.Models
{
    public class Bank
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public Guid DebitCardPaymentAccountId { get; set; }
        public Account? DebitCardPaymentAccount { get; set; }
        public Guid CreditCardPaymentAccountId { get; set; }
        public Account? CreditCardPaymentAccount { get; set; }
    }
}
