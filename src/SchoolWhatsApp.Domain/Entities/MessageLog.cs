namespace SchoolWhatsApp.Domain.Entities
{
    public class MessageLog
    {
        public int Id { get; set; }
        public int? StudentId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string MessageBody { get; set; } = string.Empty;
        public int? TemplateId { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime? SentAt { get; set; }
        public string? ErrorMessage { get; set; }
        public int? StageId { get; set; }
        public int? ClassId { get; set; }
        public string? SessionId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? StudentName { get; set; }
    }
}