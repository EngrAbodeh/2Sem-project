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
        private string connString;


        public Access ()
        {

        }

        // Method inserts a new ZIP record into the 'zip' table
        public void AddZipRecord(string country, string city)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Insert command with parameters
            using (var cmd = new NpgsqlCommand(@"
                INSERT INTO zip (country, city)
                VALUES (@country, @city)", conn))
            {
                cmd.Parameters.AddWithValue("country", country);
                cmd.Parameters.AddWithValue("city", city);
                cmd.ExecuteNonQuery();
            }

            Conn.Close();
        }


    }
}
