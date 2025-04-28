using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Access
{
    public class Access
    {

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        string connectionString = $"Host={host};Port={port};Database={database};Username={username};Password={password}";
        private string connString;


        public Access ()
        {

        }

        // Method inserts a new ZIP record into the 'zip' table
        public void AddZipRecord(string country, string city, int zip_code)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Insert command with parameters
            using (var cmd = new NpgsqlCommand(@"
        INSERT INTO zip (country, city, zip_code)
        VALUES (@country, @city, @zip_code)", conn))
            {
                cmd.Parameters.AddWithValue("country", country);
                cmd.Parameters.AddWithValue("city", city);
                cmd.Parameters.AddWithValue("zip_code", zip_code);
                cmd.ExecuteNonQuery();
            }

            Conn.Close();
        }


    }
}
