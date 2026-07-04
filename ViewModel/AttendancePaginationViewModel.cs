namespace POS.ViewModels
{
    public class AttendancePaginationViewModel
    {
        public string? SortBy { get; set; } = "LogDate";
        public string? SortOrder { get; set; } = "DESC";
        public string? SearchText { get; set; }
        public DateTime? FilterDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
