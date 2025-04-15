using System;
using System.Collections.Generic;
using Npgsql;

public void ReceiveOrder()
{
        Console.Write("Enter Order ID: ");
        int orderId = int.Parse(Console.ReadLine());

        string connString = "Host=localhost;Username=your_user;Password=your_pass;Database=OMS";

        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        string query = "SELECT status FROM orders WHERE order_id = @orderId";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("orderId", orderId);

        var status = cmd.ExecuteScalar();

        if (status != null)
        {
            Console.WriteLine($"Order Status: {status}");
        }
        else
        {
            Console.WriteLine("Order not found.");
        }
}