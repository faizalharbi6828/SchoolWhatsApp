using SchoolWhatsApp.Infrastructure.Security;
using System.Text.Json;

namespace SchoolWhatsApp.Infrastructure.WhatsApp
{
    public class SessionStorage
    {
        private readonly DpapiEncryption _encryption;
        private readonly string _sessionDir;

        public SessionStorage(DpapiEncryption encryption)
        {
            _encryption = encryption;
            _sessionDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SchoolWhatsApp", "sessions");
            Directory.CreateDirectory(_sessionDir);
        }

        public void SaveSession(string sessionId, Dictionary<string, object> data)
        {
            var json = JsonSerializer.Serialize(data);
            var encrypted = _encryption.Encrypt(json);
            File.WriteAllBytes(Path.Combine(_sessionDir, $"{sessionId}.bin"), encrypted);
        }

        public Dictionary<string, object>? LoadSession(string sessionId)
        {
            var path = Path.Combine(_sessionDir, $"{sessionId}.bin");
            if (!File.Exists(path)) return null;
            var encrypted = File.ReadAllBytes(path);
            var json = _encryption.Decrypt(encrypted);
            return JsonSerializer.Deserialize<Dictionary<string, object>>(json);
        }
    }
}