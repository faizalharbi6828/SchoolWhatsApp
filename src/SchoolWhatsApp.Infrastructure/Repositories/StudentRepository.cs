using Dapper;
using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Domain.Interfaces;
using SchoolWhatsApp.Infrastructure.Data;

namespace SchoolWhatsApp.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DatabaseContext _context;

        public StudentRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Student>("SELECT * FROM Students WHERE Id = @Id", new { Id = id });
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            var sql = @"SELECT s.*, st.Name as StageName, c.Name as ClassName
                FROM Students s
                LEFT JOIN Stages st ON s.StageId = st.Id
                LEFT JOIN Classes c ON s.ClassId = c.Id
                WHERE s.IsActive = 1 ORDER BY s.CreatedAt DESC";
            return await connection.QueryAsync<Student>(sql);
        }

        public async Task<IEnumerable<Student>> GetByClassAsync(int classId)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Student>("SELECT * FROM Students WHERE ClassId = @ClassId AND IsActive = 1", new { ClassId = classId });
        }

        public async Task<IEnumerable<Student>> GetByStageAsync(int stageId)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Student>("SELECT * FROM Students WHERE StageId = @StageId AND IsActive = 1", new { StageId = stageId });
        }

        public async Task<int> CountAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Students WHERE IsActive = 1");
        }

        public async Task<bool> ExistsAsync(string phoneNumber)
        {
            using var connection = _context.CreateConnection();
            var count = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Students WHERE PhoneNumber = @PhoneNumber", new { PhoneNumber = phoneNumber });
            return count > 0;
        }

        public async Task<int> AddAsync(Student student)
        {
            using var connection = _context.CreateConnection();
            var sql = @"INSERT INTO Students (FullName, PhoneNumber, StageId, ClassId, Notes, IsActive, CreatedAt)
                VALUES (@FullName, @PhoneNumber, @StageId, @ClassId, @Notes, @IsActive, @CreatedAt);
                SELECT last_insert_rowid();";
            return await connection.ExecuteScalarAsync<int>(sql, student);
        }

        public async Task UpdateAsync(Student student)
        {
            using var connection = _context.CreateConnection();
            var sql = @"UPDATE Students SET FullName = @FullName, PhoneNumber = @PhoneNumber, StageId = @StageId, 
                ClassId = @ClassId, Notes = @Notes, IsActive = @IsActive WHERE Id = @Id";
            await connection.ExecuteAsync(sql, student);
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("UPDATE Students SET IsActive = 0 WHERE Id = @Id", new { Id = id });
        }

        public async Task DeleteBatchAsync(List<int> ids)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("UPDATE Students SET IsActive = 0 WHERE Id IN @Ids", new { Ids = ids });
        }
    }
}