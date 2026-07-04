namespace POS.Models
{
    // ==========================================
    // Report Models: Reservation
    // ==========================================

    public class ReservationListResponse
    {
        public int? ReservationId { get; set; }
        public string? CustomerName { get; set; }
        public string? TableNumber { get; set; }
        public DateTime? ReservationDate { get; set; }
        public string? ReservationTime { get; set; }
        public int PaxCount { get; set; }
        public decimal DepositAmount { get; set; }
        public string? Status { get; set; }
    }

    public class ReservationTableUsageResponse
    {
        public string? TableNumber { get; set; }
        public int TotalReservations { get; set; }
    }

    public class ReservationPeakHourResponse
    {
        public int PeakHour { get; set; }
        public int TotalReservations { get; set; }
    }

    public class ReservationCustomerVisitsResponse
    {
        public string? CustomerName { get; set; }
        public int TotalVisits { get; set; }
    }

    public class ReservationStatusSummaryResponse
    {
        public string? Status { get; set; }
        public int TotalReservations { get; set; }
    }

    public class ReservationReportResponse
    {
        public List<ReservationListResponse>? ReservationList { get; set; }
        public List<ReservationTableUsageResponse>? TableUsage { get; set; }
        public List<ReservationPeakHourResponse>? PeakHours { get; set; }
        public List<ReservationCustomerVisitsResponse>? CustomerVisits { get; set; }
        public List<ReservationStatusSummaryResponse>? StatusSummary { get; set; }
    }
}
