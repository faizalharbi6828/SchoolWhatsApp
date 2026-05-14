using Dapper;
using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Infrastructure.Data;

namespace SchoolWhatsApp.Infrastructure.Repositories
{
    public class MessageLogRepository
    {
        private readonly DatabaseContext _context;

        public MessageLogRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(MessageLog log)
        {
            using var connection = _context.CreateConnection();
            var sql = @"INSERT INTO MessageLogs (StudentId, PhoneNumber, MessageBody, TemplateId, Status, SentAt, ErrorMessage, StageId, ClassId, SessionId, CreatedAt)
                VALUES (@StudentId, @PhoneNumber, @MessageBody, @TemplateId, @Status, @SentAt, @ErrorMessage, @StageId, @ClassId, @SessionId, @CreatedAt);
                SELECT last_insert_rowid();";
            return await connection.ExecuteScalarAsync<int>(sql, log);
        }

        public async Task UpdateStatusAsync(int id, string status, string? errorMessage = null)
        {
            using var connection = _context.CreateConnection();
            var sql = @"UPDATE MessageLogs SET Status = @Status, SentAt = @SentAt, ErrorMessage = @ErrorMessage WHERE Id = @Id";
            await connection.ExecuteAsync(sql, new { Id = id, Status = status, SentAt = DateTime.UtcNow, ErrorMessage = errorMessage });
        }

        public async Task<IEnumerable<MessageLog>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            var sql = @"SELECT m.*, s.FullName as StudentName FROM MessageLogs m
                LEFT JOIN Students s ON m.StudentId = s.Id ORDER BY m.CreatedAt DESC";
            return await connection.QueryAsync<MessageLog>(sql);
        }

        public async Task<int> CountTodayAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM MessageLogs WHERE date(SentAt) = date('now') AND Status = 'Sent'");
        }
    }
}