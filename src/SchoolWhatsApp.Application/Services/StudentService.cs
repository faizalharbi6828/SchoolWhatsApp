using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Domain.Interfaces;

namespace SchoolWhatsApp.Application.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public string CleanPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return string.Empty;
            var digits = new string(phone.Where(char.IsDigit).ToArray());
            if (digits.StartsWith("966")) return digits;
            if (digits.StartsWith("05")) return "966" + digits.Substring(1);
            if (digits.StartsWith("5")) return "966" + digits;
            return digits;
        }
    }
}