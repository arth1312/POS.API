namespace POS.Models
{
    public class FileItem
    {
        public string FileName { get; set; } = "";
        public string FileUrl { get; set; } = "";
        public long FileSizeBytes { get; set; }
        public string MimeType { get; set; } = "";
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
