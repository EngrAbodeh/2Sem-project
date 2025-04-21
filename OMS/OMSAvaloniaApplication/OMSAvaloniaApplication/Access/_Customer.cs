//using System;
//using Npgsql;

//namespace OMSAvaloniaApplication.Access
//{
//    internal class _Order
//    {
//        static string host = "localhost";
//        static int port = 5432;
//        static string database = "testdatabase";
//        static string username = "postgres";
//        static string password = "1234";

//        string _connString = $"Host={host};Port={port};Username={username};Password={password};Database={database}";

//        public void AddCustomer(string first_name, string last_name, string email, string phone_number, string address, int zip_code)
//        {
//            var conn = new NpgsqlConnection(_connString);
//            conn.Open();

//            using (var cmd = new NpgsqlCommand("INSERT INTO users (first_name, last_name, email, phone_number, address, zip_code) VALUES (@½first_name, @last_name, @email, @phone_number, @address, @zip_code)", conn))
//            {
//                cmd.Parameters.AddWithValue("first_name", first_name);
//                cmd.Parameters.AddWithValue("last_name", last_name);
//                cmd.Parameters.AddWithValue("email", email);
//                cmd.Parameters.AddWithValue("phone_number", phone_number);
//                cmd.Parameters.AddWithValue("address", address);
//                cmd.Parameters.AddWithValue("zip_code", zip_code);

//                cmd.ExecuteNonQuery();
//                Console.WriteLine("Customer added successfully.");
//            }
//        }
//    }
//}
