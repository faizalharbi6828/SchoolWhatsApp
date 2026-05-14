using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace SchoolWhatsApp.Infrastructure.Licensing
{
    public static class DeviceFingerprint
    {
        public static string GetFingerprint()
        {
            var sb = new StringBuilder();
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor");
                foreach (var obj in searcher.Get())
                {
                    sb.Append(obj["ProcessorId"]?.ToString() ?? "CPU");
                    break;
                }
            }
            catch { sb.Append("CPU"); }

            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BIOS");
                foreach (var obj in searcher.Get())
                {
                    sb.Append(obj["SerialNumber"]?.ToString() ?? "BIOS");
                    break;
                }
            }
            catch { sb.Append("BIOS"); }

            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT MACAddress FROM Win32_NetworkAdapter WHERE MACAddress IS NOT NULL");
                foreach (var obj in searcher.Get())
                {
                    var mac = obj["MACAddress"]?.ToString();
                    if (!string.IsNullOrEmpty(mac))
                    {
                        sb.Append(mac.Replace(":", ""));
                        break;
                    }
                }
            }
            catch { sb.Append("MAC"); }

            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()));
            return Convert.ToHexString(hash)[..16];
        }
    }
}