using Dapper;
using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Infrastructure.Data;

namespace SchoolWhatsApp.Infrastructure.Repositories
{
    public class StageRepository
    {
        private readonly DatabaseContext _context;

        public StageRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Stage>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Stage>("SELECT * FROM Stages ORDER BY SortOrder, Name");
        }

        public async Task<Stage?> GetByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Stage>("SELECT * FROM Stages WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> AddAsync(Stage stage)
        {
            using var connection = _context.CreateConnection();
            var sql = @"INSERT INTO Stages (Name, SortOrder, CreatedAt)
                VALUES (@Name, @SortOrder, @CreatedAt);
                SELECT last_insert_rowid();";
            return await connection.ExecuteScalarAsync<int>(sql, stage);
        }

        public async Task UpdateAsync(Stage stage)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("UPDATE Stages SET Name = @Name, SortOrder = @SortOrder WHERE Id = @Id", stage);
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("DELETE FROM Stages WHERE Id = @Id", new { Id = id });
        }
    }
}