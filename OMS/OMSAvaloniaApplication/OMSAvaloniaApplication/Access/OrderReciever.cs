//using System;
//using System.Collections.Generic;
//using Npgsql;


//public class OrderService
//{
//    // This method retrieves order details based on the provided order ID
//    public string ReceiveOrder(int ID)
//    {
//                // Defines the PostgreSQL connection string

//        string connString = "Host=localhost;Username=your_user;Password=your_pass;Database=OMS";

//        // Creates and opens a connection to the database
//        using var conn = new NpgsqlConnection(connString);
//        conn.Open();

//        // SQL query to get order details by order_id
//        string query = @"
//            SELECT status, created_on, total, shipping_address
//            FROM orders
//            WHERE order_id = @ID";

//        // Prepares the SQL command with the query and connection
//        using var cmd = new NpgsqlCommand(query, conn);
//        // Adds parameter to prevent SQL injection
//        cmd.Parameters.AddWithValue("ID", ID);
//        // Executes the command and retrieve the results
//        using var reader = cmd.ExecuteReader();


//    }
//}