namespace POS.Models.FeedbackModel
{
    public class FeedbackRequest
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int FoodRating { get; set; }
        public int ServiceRating { get; set; }
        public int AmbienceRating { get; set; }
        public string? Comments { get; set; }
        public string CreatedBy { get; set; } = "System";
    }

    public class FeedbackResponse
    {
        public int FeedbackId { get; set; }
        public Guid PublicId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int FoodRating { get; set; }
        public int ServiceRating { get; set; }
        public int AmbienceRating { get; set; }
        public string? Comments { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class FeedbackSummaryResponse
    {
        public int TotalFeedbacks { get; set; }
        public decimal AvgFoodRating { get; set; }
        public decimal AvgServiceRating { get; set; }
        public decimal AvgAmbienceRating { get; set; }
    }
}
