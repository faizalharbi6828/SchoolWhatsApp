namespace SchoolWhatsApp.Domain.Entities
{
    public class Class
    {
        public int Id { get; set; }
        public int StageId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? StageName { get; set; }
    }
}