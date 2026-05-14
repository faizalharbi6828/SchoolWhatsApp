namespace SchoolWhatsApp.Domain.DTOs
{
    public class SendJob
    {
        public string Phone { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public string? SessionId { get; set; }
    }
}