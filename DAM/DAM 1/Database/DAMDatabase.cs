using Npgsql;
using System;
using System.IO;

namespace DAM_1
{
    public class DAMDatabase
    {
        private readonly string connString = "Host=localhost;Port=5432;Database=2nd_sem-2-DAM;Username=2nd_sem_user;Password=Password";

        public void StartDatabase()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                // Create media table if it doesn't exist
                string createTableQuery = @"
                    DROP TABLE IF EXISTS media;

                    CREATE TABLE media (
                        id SERIAL PRIMARY KEY,
                        filename TEXT NOT NULL,
                        size BIGINT NOT NULL,
                        type TEXT NOT NULL,
                        upload_timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        path TEXT NOT NULL,
                        tags TEXT[],
                        metadata JSONB,
                        transformations JSONB DEFAULT '{}'
                    );";

                using (var cmd = new NpgsqlCommand(createTableQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // inserting data in table
                string insertDataInTableQuery = @"
                    INSERT INTO media (filename, size, type, path, tags, metadata)
                    VALUES
                        ('example1.mp4', 102400, 'video/mp4', '/media/example1.mp4', ARRAY['video', 'tutorial'], '{}'),
                        ('example2.png', 51200, 'image/png', '/media/example2.png', ARRAY['image', 'screenshot'], '{}');";
                using (var cmd = new NpgsqlCommand(insertDataInTableQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
        }

        public void InsertFilesFromDirectory(string relativePath)
        {
            string absolutePath = Path.GetFullPath(relativePath);

            if (!Directory.Exists(absolutePath))
            {
                Console.WriteLine($"Directory not found: {absolutePath}");
                return;
            }

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string[] files = Directory.GetFiles(absolutePath);
                foreach (var file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    string fileType = GetFileType(fileInfo.Extension);

                    string query = @"
                        INSERT INTO media (filename, size, type, path, tags, metadata, transformations)
                        VALUES (@filename, @size, @type, @path, @tags, @metadata::jsonb, @transformations::jsonb);";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@filename", fileInfo.Name);
                        cmd.Parameters.AddWithValue("@size", fileInfo.Length);
                        cmd.Parameters.AddWithValue("@type", fileType);
                        cmd.Parameters.AddWithValue("@path", fileInfo.FullName);
                        cmd.Parameters.AddWithValue("@tags", new string[] { "auto-imported" });
                        cmd.Parameters.AddWithValue("@metadata", "{}");
                        cmd.Parameters.AddWithValue("@transformations", "{}");

                        cmd.ExecuteNonQuery();
                    }
                }
                conn.Close();
            }
        }

        private string GetFileType(string extension)
        {
            return extension.ToLower() switch
            {
                ".jpg" or ".png" or ".gif" => "image",
                ".mp4" or ".avi" or ".mov" => "video",
                ".mp3" or ".wav" => "audio",
                _ => "unknown"
            };
        }
    }
}
