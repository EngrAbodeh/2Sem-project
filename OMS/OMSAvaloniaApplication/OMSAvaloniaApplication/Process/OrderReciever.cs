using System;
using System.Collections.Generic;
using Npgsql;


public class OrderService
{
    public string ReceiveOrder(int ID)
    {
        string connString = "Host=localhost;Username=your_user;Password=your_pass;Database=OMS";

        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        string query = @"
            SELECT status, created_on, total, shipping_address
            FROM orders
            WHERE order_id = @ID";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("ID", ID);

        using var reader = cmd.ExecuteReader();


    }
}