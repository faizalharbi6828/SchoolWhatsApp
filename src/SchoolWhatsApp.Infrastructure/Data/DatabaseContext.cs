using Microsoft.Data.Sqlite;
using System.Threading.Tasks;

namespace SchoolWhatsApp.Infrastructure.Data
{
    public class DatabaseContext
    {
        private readonly string _connectionString;

        public DatabaseContext(string dbPath)
        {
            _connectionString = $"Data Source={dbPath};";
        }

        public SqliteConnection CreateConnection()
        {
            return new SqliteConnection(_connectionString);
        }

        public async Task InitializeAsync()
        {
            using var connection = CreateConnection();
            await connection.OpenAsync();

            var sql = @"
                CREATE TABLE IF NOT EXISTS Students (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    PhoneNumber TEXT NOT NULL,
                    StageId INTEGER,
                    ClassId INTEGER,
                    Notes TEXT,
                    IsActive INTEGER DEFAULT 1,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS Stages (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    SortOrder INTEGER DEFAULT 0,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS Classes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StageId INTEGER NOT NULL,
                    Name TEXT NOT NULL,
                    SortOrder INTEGER DEFAULT 0,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS Templates (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Body TEXT NOT NULL,
                    Variables TEXT,
                    Category TEXT,
                    IsActive INTEGER DEFAULT 1,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS Violations (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Category TEXT,
                    Severity INTEGER DEFAULT 1,
                    IsActive INTEGER DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS MessageLogs (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentId INTEGER,
                    PhoneNumber TEXT NOT NULL,
                    MessageBody TEXT NOT NULL,
                    TemplateId INTEGER,
                    Status TEXT NOT NULL,
                    SentAt TEXT,
                    ErrorMessage TEXT,
                    StageId INTEGER,
                    ClassId INTEGER,
                    SessionId TEXT,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS Licenses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    DeviceFingerprint TEXT NOT NULL,
                    LicenseCode TEXT NOT NULL,
                    ExpiryDate TEXT NOT NULL,
                    IsActive INTEGER DEFAULT 1,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );
            ";

            using var command = new SqliteCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
    }
}