namespace POS.Models
{
    public class OrderPayment
    {
        public int OrderPaymentId { get; set; }
        public Guid PublicId { get; set; }
        public int OrderId { get; set; }
        public int PaymentMethodId { get; set; }
        public string CardHolderName { get; set; }
        public string CardNumber { get; set; }
        public decimal AmountReceived { get; set; }
        public decimal ChangeReturned { get; set; }
        public string TransactionStatus { get; set; }
        public string TransactionNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

}