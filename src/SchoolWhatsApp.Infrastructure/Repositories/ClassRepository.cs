using Dapper;
using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Infrastructure.Data;

namespace SchoolWhatsApp.Infrastructure.Repositories
{
    public class ClassRepository
    {
        private readonly DatabaseContext _context;

        public ClassRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Class>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            var sql = @"SELECT c.*, s.Name as StageName FROM Classes c
                JOIN Stages s ON c.StageId = s.Id ORDER BY c.SortOrder, c.Name";
            return await connection.QueryAsync<Class>(sql);
        }

        public async Task<IEnumerable<Class>> GetByStageAsync(int stageId)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Class>("SELECT * FROM Classes WHERE StageId = @StageId ORDER BY SortOrder, Name", new { StageId = stageId });
        }

        public async Task<int> AddAsync(Class cls)
        {
            using var connection = _context.CreateConnection();
            var sql = @"INSERT INTO Classes (StageId, Name, SortOrder, CreatedAt)
                VALUES (@StageId, @Name, @SortOrder, @CreatedAt);
                SELECT last_insert_rowid();";
            return await connection.ExecuteScalarAsync<int>(sql, cls);
        }

        public async Task UpdateAsync(Class cls)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("UPDATE Classes SET StageId = @StageId, Name = @Name, SortOrder = @SortOrder WHERE Id = @Id", cls);
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("DELETE FROM Classes WHERE Id = @Id", new { Id = id });
        }
    }
}