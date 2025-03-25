using Npgsql;
namespace DAM_1;

public class DAMDatabase
{
    public void StartDatabase()
    {
        //define the connection
        string host = "localhost";
        int port = 5432;
        string database = "2nd_sem-2-DAM";
        string username = "2nd_sem_user";
        string password = "Password";

        string connString = $"Host={host};Port={port};Database={database};Username={username};Password={password}";

        // connect to the database

        using (var conn = new NpgsqlConnection(connString))
        {
            conn.Open();

            // creating the table in the database

            string query = @"
                    DROP TABLE IF EXISTS media;
                    CREATE TABLE media (
                        id SERIAL PRIMARY KEY,
                        filename TEXT NOT NULL,
                        size BIGINT NOT NULL,
                        type TEXT NOT NULL,
                        upload_timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        path TEXT NOT NULL, -- Stores the absolute file path (e.g., C:\uploads\video1.mp4)
                        tags TEXT[], -- Searchable tags
                        metadata JSONB, -- Video/image metadata
                        transformations JSONB DEFAULT '{}' -- Stores paths to thumbnails, resized images, or compressed videos
                    );";
            using (var cmd = new NpgsqlCommand(query, conn))
            {
                cmd.ExecuteNonQuery();
            }

            conn.Close();
        }
    }
}
