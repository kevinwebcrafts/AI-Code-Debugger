using Microsoft.Data.Sqlite;
using CodeDebugger.Models;

namespace CodeDebugger.Services
{
    public class DbService
    {
        private readonly string _connectionString;

        public DbService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public async Task InitDatabaseAsync()
        {
            using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var cmdText = @"
                CREATE TABLE IF NOT EXISTS code_analysis (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    language TEXT NOT NULL,
                    code TEXT NOT NULL,
                    ai_response TEXT NOT NULL,
                    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                )";
            using var cmd = new SqliteCommand(cmdText, conn);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> InsertAnalysisAsync(string language, string code, string aiResponse)
        {
            using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var cmdText = @"
                INSERT INTO code_analysis (language, code, ai_response, created_at) 
                VALUES (@language, @code, @aiResponse, @createdAt);
                SELECT last_insert_rowid();";
                
            using var cmd = new SqliteCommand(cmdText, conn);
            cmd.Parameters.AddWithValue("@language", language);
            cmd.Parameters.AddWithValue("@code", code);
            cmd.Parameters.AddWithValue("@aiResponse", aiResponse);
            cmd.Parameters.AddWithValue("@createdAt", DateTime.UtcNow);

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<List<CodeAnalysis>> GetAllAnalysesAsync()
        {
            var analyses = new List<CodeAnalysis>();

            using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var cmdText = "SELECT id, language, code, ai_response, created_at FROM code_analysis ORDER BY created_at DESC";
            using var cmd = new SqliteCommand(cmdText, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                analyses.Add(new CodeAnalysis
                {
                    Id = reader.GetInt32(0),
                    Language = reader.GetString(1),
                    Code = reader.GetString(2),
                    AiResponse = reader.GetString(3),
                    CreatedAt = reader.GetDateTime(4)
                });
            }

            return analyses;
        }
    }
}
