using System;
using System.Data;
using System.IO;
using Microsoft.Data.Sqlite;  // Use Microsoft.Data.Sqlite instead of System.Data.SQLite
using Dapper;

public class DAMFileDatabaseService
{
    private readonly string _connectionString = "Data Source=dam_project.db;";

    public DAMFileDatabaseService()
    {
        if (!File.Exists("dam_project.db"))
        {
            InitializeDatabase();
        }
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText =
            @"
            CREATE TABLE IF NOT EXISTS Files (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FileName TEXT NOT NULL,
                FilePath TEXT NOT NULL,
                UploadedAt DATETIME DEFAULT CURRENT_TIMESTAMP
            );
        ";
        command.ExecuteNonQuery();
    }

    public void SaveFileMetadata(string fileName, string filePath)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Execute("INSERT INTO Files (FileName, FilePath) VALUES (@FileName, @FilePath)",
            new { FileName = fileName, FilePath = filePath });
    }

    public string GetFilePathById(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        return connection.QueryFirstOrDefault<string>("SELECT FilePath FROM Files WHERE Id = @Id", new { Id = id });
    }
}