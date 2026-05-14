using Dapper;
using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Domain.Interfaces;
using SchoolWhatsApp.Infrastructure.Data;
using SchoolWhatsApp.Infrastructure.Security;

namespace SchoolWhatsApp.Infrastructure.Licensing
{
    public class LicenseValidator : ILicenseValidator
    {
        private readonly DatabaseContext _context;
        private readonly string _deviceFingerprint;

        public LicenseValidator(DatabaseContext context, DpapiEncryption encryption)
        {
            _context = context;
            _deviceFingerprint = DeviceFingerprint.GetFingerprint();
        }

        public bool IsActivated()
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT * FROM Licenses WHERE DeviceFingerprint = @DeviceFingerprint AND IsActive = 1";
            var license = connection.QuerySingleOrDefault<LicenseInfo>(sql, new { DeviceFingerprint = _deviceFingerprint });
            if (license == null) return false;
            return license.ExpiryDate > DateTime.UtcNow;
        }

        public async Task<bool> ActivateAsync(string licenseCode)
        {
            if (licenseCode == "6816828")
            {
                var expiryDate = DateTime.UtcNow.AddMonths(6);
                using var connection = _context.CreateConnection();
                var sql = @"INSERT INTO Licenses (DeviceFingerprint, LicenseCode, ExpiryDate, IsActive, CreatedAt)
                    VALUES (@DeviceFingerprint, @LicenseCode, @ExpiryDate, 1, @CreatedAt)
                    ON CONFLICT(DeviceFingerprint) DO UPDATE SET
                        LicenseCode = @LicenseCode, ExpiryDate = @ExpiryDate, IsActive = 1";
                await connection.ExecuteAsync(sql, new
                {
                    DeviceFingerprint = _deviceFingerprint,
                    LicenseCode = licenseCode,
                    ExpiryDate = expiryDate,
                    CreatedAt = DateTime.UtcNow
                });
                return true;
            }
            return false;
        }

        public int? GetDaysRemaining()
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT * FROM Licenses WHERE DeviceFingerprint = @DeviceFingerprint AND IsActive = 1";
            var license = connection.QuerySingleOrDefault<LicenseInfo>(sql, new { DeviceFingerprint = _deviceFingerprint });
            if (license == null) return null;
            var days = (license.ExpiryDate - DateTime.UtcNow).Days;
            return days > 0 ? days : 0;
        }
    }
}