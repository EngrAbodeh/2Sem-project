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

        //comment
        public void AddZipRecord(string country, string city)
        {
            //comment
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // comment
            string query = "INSERT INTO zip (country, city) VALUES (@country, @city)";

            //comment
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("country", country);
            cmd.Parameters.AddWithValue("city", city);

            cmd.ExecuteNonQuery();
        }

    }
}
