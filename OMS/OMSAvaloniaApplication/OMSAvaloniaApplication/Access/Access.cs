using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMSAvaloniaApplication.Process;

namespace OMSAvaloniaApplication.Access
{
    public class Access
    {
        private static Access access_instance;
        private OMSAvaloniaApplication.Process.Process process_instance;

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        private string connString;


        public Access ()
        {
            this.process_instance = OMSAvaloniaApplication.Process.Process.GetInstance();
        }


        public static Access GetInstance()
        {
            if (access_instance == null)
            {
                access_instance = new Access();
            }
            return access_instance;
        }






        // Method inserts a new ZIP record into the 'zip' table
        public void AddZipRecord(string country, string city)
        {
            // Establishes a new connection to the PostgreSQL database using the connection string
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Defines the SQL query to insert a new row into the zip table
            string query = "INSERT INTO zip (country, city) VALUES (@country, @city)";

            // Safely adds parameters to the SQL command to avoid SQL injection
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("country", country);
            cmd.Parameters.AddWithValue("city", city);

            cmd.ExecuteNonQuery();
        }

    }
}
