namespace POS.Models
{
    public class PaymentMethodMaster
    {
        public int PaymentMethodId { get; set; }
        public Guid PublicId { get; set; }
        public string PaymentMethodName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

}