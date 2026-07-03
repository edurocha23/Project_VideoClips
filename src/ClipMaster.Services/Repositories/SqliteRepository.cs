using System;
using System.IO;
using Microsoft.Data.Sqlite;
using System.Threading.Tasks;

namespace ClipMaster.Services.Repositories
{
    /// <summary>
    /// Repositório simples para histórico usando SQLite.
    /// Este é um stub inicial; em produção use migrations e acesso assíncrono robusto.
    /// </summary>
    public class SqliteRepository
    {
        private readonly string _dbPath;

        public SqliteRepository(string? dbPath = null)
        {
            _dbPath = dbPath ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClipMaster", "clipmaster.db");
            EnsureDatabase();
        }

        private void EnsureDatabase()
        {
            var dir = Path.GetDirectoryName(_dbPath) ?? string.Empty;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Downloads (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Source TEXT NOT NULL,
                                    Path TEXT NOT NULL,
                                    CreatedAt TEXT NOT NULL
                                );";
            cmd.ExecuteNonQuery();
        }

        public Task AddDownloadAsync(string source, string path)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Downloads (Source, Path, CreatedAt) VALUES ($s, $p, $c)";
            cmd.Parameters.AddWithValue("$s", source);
            cmd.Parameters.AddWithValue("$p", path);
            cmd.Parameters.AddWithValue("$c", DateTime.UtcNow.ToString("o"));
            cmd.ExecuteNonQuery();
            return Task.CompletedTask;
        }
    }
}
