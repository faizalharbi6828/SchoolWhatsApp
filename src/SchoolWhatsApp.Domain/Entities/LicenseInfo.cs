namespace SchoolWhatsApp.Domain.Entities
{
    public class LicenseInfo
    {
        public int Id { get; set; }
        public string DeviceFingerprint { get; set; } = string.Empty;
        public string LicenseCode { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}