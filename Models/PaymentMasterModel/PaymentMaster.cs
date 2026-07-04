namespace POS.Models
{
    public class PaymentMaster
    {
        public int PaymentId { get; set; }
        public Guid PublicId { get; set; }
        public int ReservationId { get; set; }
        public int PaymentMethodId { get; set; }
        public string? CardHolderName { get; set; }
        public string? CardNumber { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

}