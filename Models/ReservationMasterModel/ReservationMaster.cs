namespace POS.Models
{
    public class ReservationMaster
    {
        public int ReservationId { get; set; }
        public Guid PublicId { get; set; }
        public int CustomerId { get; set; }
        public int TableId { get; set; }
        public DateTime ReservationDate { get; set; }
        public string ReservationTime { get; set; }
        public int PaxCount { get; set; }
        public decimal DepositAmount { get; set; }
        public string Status { get; set; }
        public string CustomerNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

}