    namespace OMSAvaloniaApplication.Access
    {
    private void return_item_list(string reason, string return_status, DateTime processed_on, int quantity_returned, int order_id, int item_id )
    {
        string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        int return_id;
        using (var cmd = new NpgsqlCommand(@"
    INSERT INTO returned_item_list (order_id, item_id, reason, return_status, processed_on, quantity_returned) 
    VALUES (@order_id, @item_id, @reason, @return_status, @processed_on, @quantity_returned) 
    RETURNING return_id", conn))
        {
            cmd.Parameters.AddWithValue("order_id", order_id);
            cmd.Parameters.AddWithValue("item_id", item_id);
            cmd.Parameters.AddWithValue("reason", reason);
            cmd.Parameters.AddWithValue("return_status", return_status);
            cmd.Parameters.AddWithValue("processed_on", processed_on);
            cmd.Parameters.AddWithValue("quantity_returned", quantity_returned);
            return_id = (int)cmd.ExecuteScalar();
            Console.WriteLine("step 9 done");
        }

        conn.Close();
    }
    }