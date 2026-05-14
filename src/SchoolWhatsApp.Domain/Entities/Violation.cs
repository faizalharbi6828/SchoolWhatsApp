namespace SchoolWhatsApp.Domain.Entities
{
    public class Violation
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int Severity { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}