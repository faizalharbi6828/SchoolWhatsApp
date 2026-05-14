using Dapper;
using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Infrastructure.Data;

namespace SchoolWhatsApp.Infrastructure.Repositories
{
    public class ViolationRepository
    {
        private readonly DatabaseContext _context;

        public ViolationRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Violation>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Violation>("SELECT * FROM Violations WHERE IsActive = 1 ORDER BY Category, Name");
        }

        public async Task<Violation?> GetByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Violation>("SELECT * FROM Violations WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> AddAsync(Violation violation)
        {
            using var connection = _context.CreateConnection();
            var sql = @"INSERT INTO Violations (Name, Category, Severity, IsActive)
                VALUES (@Name, @Category, @Severity, @IsActive);
                SELECT last_insert_rowid();";
            return await connection.ExecuteScalarAsync<int>(sql, violation);
        }

        public async Task UpdateAsync(Violation violation)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("UPDATE Violations SET Name = @Name, Category = @Category, Severity = @Severity WHERE Id = @Id", violation);
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("UPDATE Violations SET IsActive = 0 WHERE Id = @Id", new { Id = id });
        }
    }
}