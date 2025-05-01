using Npgsql;
using OMSAvaloniaApplication.Process;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Access
{
    public class Customer_Handler
    {
        private static Customer_Handler customer_handler_instance;
        private Access access_instance;

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        private string connString;


        private Customer_Handler()
        {
            this.access_instance = Access.GetInstance();
        }


        public static Customer_Handler GetInstance()
        {
            if (customer_handler_instance == null)
            {
                customer_handler_instance = new Customer_Handler();
            }
            return customer_handler_instance;
        }


        public int Add_Customer_toDatabase (Process.Customer new_customer)
        {

            // calls all the insert method to create an new order in the database. 
            int temp_customer_id, temp_zip_id;

            // Step 1. insert ZIP.
            temp_zip_id = InsertZIP(string country, string city, int zip_code);

            // Step 2. insert customer.
            temp_customer_id = InsertCustomer(string first_name, string last_name, string email, int phone_number, string address, temp_zip_id);

            return temp_customer_id;

        }




        public int InsertZIP(string country, string city, int zip_code)
        {
            // Create and connect to the database, using the "connString". 
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            int zip_id;

            // Creates the Quary to be send/executed by the database. 
            // "RETURNING order_id" returns the ID.
            using (var cmd = new NpgsqlCommand(@"
            INSERT INTO zip (country, city, zip_code)
            VALUES (@country, @city, @zip_code)
            ON CONFLICT (zip_code, city, country) DO NOTHING
            RETURNING id", conn))
            {
                // Fills up the quary with the data needed. 
                cmd.Parameters.AddWithValue("country", country);
                cmd.Parameters.AddWithValue("city", city);
                cmd.Parameters.AddWithValue("zip_code", zip_code);

                // Sends/executer the quary and returns an int value (the ID). 
                var result = cmd.ExecuteScalar();


                if (result != null)
                {
                    zip_id = (int)result;
                }
                else
                {
                    // Creates the Quary to be send/executed by the database. 
                    // "RETURNING order_id" returns the ID.
                    using var fetchCmd = new NpgsqlCommand(@"
                    SELECT id FROM zip 
                    WHERE country = @country AND city = @city AND zip_code = @zip_code", conn);

                    // Fills up the quary with the data needed. 
                    fetchCmd.Parameters.AddWithValue("country", country);
                    fetchCmd.Parameters.AddWithValue("city", city);
                    fetchCmd.Parameters.AddWithValue("zip_code", zip_code);

                    // Sends/executer the quary and returns an int value (the ID). 
                    zip_id = (int)fetchCmd.ExecuteScalar();
                }
            }

            return zip_id;
            
            //conn.Close();
        }




        public int InsertCustomer(string first_name, string last_name, string email, int phone_number, string address, int zip_id)
        {
            // Create and connect to the database, using the "connString". 
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Creates the Quary to be send/executed by the database. 
            // "RETURNING order_id" returns the ID.
            using var cmd = new NpgsqlCommand(@"
            INSERT INTO customer (first_name, last_name, email, phone_number, address, zip_id) 
            VALUES (@first_name, @last_name, @email, @phone_number, @address, @zip_id)
            RETURNING customer_id", conn);

            // Fills up the quary with the data needed. 
            cmd.Parameters.AddWithValue("first_name", first_name);
            cmd.Parameters.AddWithValue("last_name", last_name);
            cmd.Parameters.AddWithValue("email", email);
            cmd.Parameters.AddWithValue("phone_number", phone_number);
            cmd.Parameters.AddWithValue("address", address);
            cmd.Parameters.AddWithValue("zip_id", zip_id);

            // Sends/executer the quary and returns an int value (the ID). 
            return (int)cmd.ExecuteScalar();

            //conn.Close();
        }







    }
}
