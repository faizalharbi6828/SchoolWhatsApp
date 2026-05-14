using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Domain.Interfaces;

namespace SchoolWhatsApp.Application.Services
{
    public class ImportService
    {
        private readonly IStudentRepository _repo;

        public ImportService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<(int imported, int skipped, List<string> errors)> ImportStudentsAsync(
            List<StudentImportRow> rows, int stageId, int classId)
        {
            var imported = 0;
            var skipped = 0;
            var errors = new List<string>();

            foreach (var row in rows)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(row.Phone) || string.IsNullOrWhiteSpace(row.Name))
                    {
                        skipped++;
                        continue;
                    }

                    var cleanPhone = new string(row.Phone.Where(char.IsDigit).ToArray());
                    if (cleanPhone.StartsWith("05")) cleanPhone = "966" + cleanPhone.Substring(1);
                    else if (cleanPhone.StartsWith("5")) cleanPhone = "966" + cleanPhone;

                    if (await _repo.ExistsAsync(cleanPhone))
                    {
                        skipped++;
                        continue;
                    }

                    await _repo.AddAsync(new Student
                    {
                        FullName = row.Name.Trim(),
                        PhoneNumber = cleanPhone,
                        StageId = stageId,
                        ClassId = classId,
                        IsActive = true
                    });
                    imported++;
                }
                catch (Exception ex)
                {
                    errors.Add($"{row.Name}: {ex.Message}");
                }
            }

            return (imported, skipped, errors);
        }
    }

    public class StudentImportRow
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}