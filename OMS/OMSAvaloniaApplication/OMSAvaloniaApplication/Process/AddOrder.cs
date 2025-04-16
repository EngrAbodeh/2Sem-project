using System;
using Npgsql;
namespace OMSAvaloniaApplication
{
    internal class AddOrder
    {
        // Database connection info
        static string host = "localhost";
        static int port = 5432;
        static string database = "postgres";
        static string username = "postgres";
        static string password = "1234";
        string _connString = $"Host={host};Port={port};Database={database};Username={username};Password={password}";

        public void InsertOrder(string status, int order_id, DateTime createdOn, int costumer_id)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            // Insert command with parameters
            using (var cmd = new NpgsqlCommand(@"
    INSERT INTO orders (status, order_id, created_on, customer_id) 
    VALUES (@status, @order_id, @created_on, @customer_id)", conn))
            {
                cmd.Parameters.AddWithValue("status", status);
                cmd.Parameters.AddWithValue("order_id", order_id);
                cmd.Parameters.AddWithValue("created_on", createdOn);
                cmd.Parameters.AddWithValue("customer_id", costumer_id); // Also consider renaming variable to customer_id
                cmd.ExecuteNonQuery();
            }

            conn.Close();
        }
    }
}