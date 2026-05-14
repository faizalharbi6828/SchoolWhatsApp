using SchoolWhatsApp.Domain.Entities;

namespace SchoolWhatsApp.Domain.Interfaces
{
    public interface IStudentRepository
    {
        Task<Student?> GetByIdAsync(int id);
        Task<IEnumerable<Student>> GetAllAsync();
        Task<IEnumerable<Student>> GetByClassAsync(int classId);
        Task<IEnumerable<Student>> GetByStageAsync(int stageId);
        Task<int> CountAsync();
        Task<bool> ExistsAsync(string phoneNumber);
        Task<int> AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(int id);
        Task DeleteBatchAsync(List<int> ids);
    }
}