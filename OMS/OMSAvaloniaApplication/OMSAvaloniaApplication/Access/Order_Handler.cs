using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Access
{
    public class Order_Handler
    {

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        private string connString;

        public Order_Handler ()
        {

        }

        public void InsertOrder(string status, int order_id, DateTime createdOn, int costomer_id)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            // Insert command with parameters
            using (var cmd = new NpgsqlCommand(@"
    INSERT INTO orders (status, order_id, created_on, customer_id) 
    VALUES (@status, @order_id, @created_on, @customer_id)", conn))
            {
                cmd.Parameters.AddWithValue("status", status);
                cmd.Parameters.AddWithValue("order_id", order_id);
                cmd.Parameters.AddWithValue("created_on", createdOn);
                cmd.Parameters.AddWithValue("customer_id", costomer_id);
                cmd.ExecuteNonQuery();
            }

            conn.Close();
        }


        public string ReceiveOrder(int ID)
        {
            // Defines the PostgreSQL connection string

            string connString = "Host=localhost;Username=your_user;Password=your_pass;Database=OMS";

            // Creates and opens a connection to the database
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // SQL query to get order details by order_id
            string query = @"
            SELECT status, created_on, total, shipping_address
            FROM orders
            WHERE order_id = @ID";

            // Prepares the SQL command with the query and connection
            using var cmd = new NpgsqlCommand(query, conn);

            // Adds parameter to prevent SQL injection
            cmd.Parameters.AddWithValue("ID", ID);

            // Executes the command and retrieve the results
            using var reader = cmd.ExecuteReader();

            // Return string here????
        if (reader.Read())
        {
            string status = reader.GetString(0);
            DateTime createdOn = reader.GetDateTime(1);
            decimal total = reader.GetDecimal(2);
            string address = reader.GetString(3);

            return $"Order #{ID}\nDate: {createdOn}\nStatus: {status}\nTotal: {total:C}\nAddress: {address}";
        }
        else
        {
            throw new Exception("Order not found.");
        }

        catch (Exception ex)
            {
            return $"Error: {ex.Message}";
            }

    }

}





