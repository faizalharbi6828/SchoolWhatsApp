using Dapper;
using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Infrastructure.Data;

namespace SchoolWhatsApp.Infrastructure.Repositories
{
    public class TemplateRepository
    {
        private readonly DatabaseContext _context;

        public TemplateRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Template>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Template>("SELECT * FROM Templates WHERE IsActive = 1 ORDER BY Name");
        }

        public async Task<Template?> GetByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Template>("SELECT * FROM Templates WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> AddAsync(Template template)
        {
            using var connection = _context.CreateConnection();
            var sql = @"INSERT INTO Templates (Name, Body, Variables, Category, IsActive, CreatedAt)
                VALUES (@Name, @Body, @Variables, @Category, @IsActive, @CreatedAt);
                SELECT last_insert_rowid();";
            return await connection.ExecuteScalarAsync<int>(sql, template);
        }

        public async Task UpdateAsync(Template template)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("UPDATE Templates SET Name = @Name, Body = @Body, Variables = @Variables, Category = @Category WHERE Id = @Id", template);
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("UPDATE Templates SET IsActive = 0 WHERE Id = @Id", new { Id = id });
        }
    }
}