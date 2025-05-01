   namespace OMSAvaloniaApplication.Access
   {
    private int InsertOrder(string status, DateTime created_on, decimal total, string shipping_address, decimal delivery_fee, int shipping_option_id, int customer_id)
    {
        const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        using var cmd = new NpgsqlCommand(@"
        INSERT INTO orders (shipping_option_id, delivery_fee, status, created_on, total, shipping_address, customer_id)
        VALUES (@shipping_option_id, @delivery_fee, @status, @created_on, @total, @shipping_address, @customer_id)
        RETURNING order_id", conn);

        cmd.Parameters.AddWithValue("shipping_option_id", shipping_option_id);
        cmd.Parameters.AddWithValue("delivery_fee", delivery_fee);
        cmd.Parameters.AddWithValue("status", status);
        cmd.Parameters.AddWithValue("created_on", created_on);
        cmd.Parameters.AddWithValue("total", total);
        cmd.Parameters.AddWithValue("shipping_address", shipping_address);
        cmd.Parameters.AddWithValue("customer_id", customer_id);

        return (int)cmd.ExecuteScalar();
        conn.Close();
    }
}