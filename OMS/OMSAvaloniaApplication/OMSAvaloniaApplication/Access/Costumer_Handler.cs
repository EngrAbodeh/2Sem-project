using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Access
{
    public class Customer_Handler
    {

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        private string connString;

        public Customer_Handler ()
        {

        }

        public void AddCustomer(string first_name, string last_name, string email, string phone_number, string address, int zip_code)
        {
            var conn = new NpgsqlConnection(connString);
            conn.Open();

            using (var cmd = new NpgsqlCommand("INSERT INTO users (first_name, last_name, email, phone_number, address, zip_code) VALUES (@½first_name, @last_name, @email, @phone_number, @address, @zip_code)", conn))
            {
                cmd.Parameters.AddWithValue("first_name", first_name);
                cmd.Parameters.AddWithValue("last_name", last_name);
                cmd.Parameters.AddWithValue("email", email);
                cmd.Parameters.AddWithValue("phone_number", phone_number);
                cmd.Parameters.AddWithValue("address", address);
                cmd.Parameters.AddWithValue("zip_code", zip_code);

                cmd.ExecuteNonQuery();
                Console.WriteLine("Customer added successfully.");
            }
        }

    }
}
