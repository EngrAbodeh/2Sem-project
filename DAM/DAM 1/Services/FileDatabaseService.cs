using System;
using System.IO;
using Microsoft.Data.Sqlite;
using Dapper;

public class FileDatabaseService
{
    private readonly string _connectionString = "Data Source=dam_project.db;";
    private readonly string _storagePath = "C:\\DAM_Storage"; // Sørg for, at dette er din ønskede lagringssti.

    public FileDatabaseService()
    {
        if (!File.Exists("dam_project.db"))
        {
            InitializeDatabase();
        }

        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = @"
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

    public void DeleteFile(int id)
    {
        string filePath = GetFilePathById(id);
        if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        using var connection = new SqliteConnection(_connectionString);
        connection.Execute("DELETE FROM Files WHERE Id = @Id", new { Id = id });
    }

    public void RenameFile(int id, string newFileName)
    {
        string oldFilePath = GetFilePathById(id);
        if (!string.IsNullOrEmpty(oldFilePath) && File.Exists(oldFilePath))
        {
            string newFilePath = Path.Combine(_storagePath, newFileName);
            File.Move(oldFilePath, newFilePath);

            using var connection = new SqliteConnection(_connectionString);
            connection.Execute("UPDATE Files SET FileName = @FileName, FilePath = @FilePath WHERE Id = @Id",
                new { FileName = newFileName, FilePath = newFilePath, Id = id });
        }
    }

    public void MoveFile(int id, string newDirectory)
    {
        string oldFilePath = GetFilePathById(id);
        if (!string.IsNullOrEmpty(oldFilePath) && File.Exists(oldFilePath))
        {
            string newDirectoryPath = Path.Combine(_storagePath, newDirectory);
            if (!Directory.Exists(newDirectoryPath))
            {
                Directory.CreateDirectory(newDirectoryPath);
            }

            string newFilePath = Path.Combine(newDirectoryPath, Path.GetFileName(oldFilePath));
            File.Move(oldFilePath, newFilePath);

            using var connection = new SqliteConnection(_connectionString);
            connection.Execute("UPDATE Files SET FilePath = @FilePath WHERE Id = @Id",
                new { FilePath = newFilePath, Id = id });
        }
    }
}