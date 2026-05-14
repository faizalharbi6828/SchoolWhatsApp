using System.Security.Cryptography;
using System.Text;

namespace SchoolWhatsApp.Infrastructure.Security
{
    public class DpapiEncryption
    {
        public byte[] Encrypt(string plainText)
        {
            var bytes = Encoding.UTF8.GetBytes(plainText);
            return ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
        }

        public string Decrypt(byte[] encryptedData)
        {
            var bytes = ProtectedData.Unprotect(encryptedData, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}