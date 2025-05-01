    namespace OMSAvaloniaApplication.Access
    {
    private int InsertShipping(int order_id, string shipping_method, string tracking_number, DateTime shipped_on, DateTime estimated_delivery, string shipping_status)
    {
        const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        using var cmd = new NpgsqlCommand(@"
        INSERT INTO shipping (order_id, shipping_method, tracking_number, shipped_on, estimated_delivery, status) 
        VALUES (@order_id, @shipping_method, @tracking_number, @shipped_on, @estimated_delivery, @status) 
        ON CONFLICT (tracking_number) DO NOTHING
        RETURNING shipping_id", conn);

        cmd.Parameters.AddWithValue("order_id", order_id);
        cmd.Parameters.AddWithValue("shipping_method", shipping_method);
        cmd.Parameters.AddWithValue("tracking_number", tracking_number);
        cmd.Parameters.AddWithValue("shipped_on", shipped_on);
        cmd.Parameters.AddWithValue("estimated_delivery", estimated_delivery);
        cmd.Parameters.AddWithValue("status", shipping_status);

        var result = cmd.ExecuteScalar();
        if (result != null)
            return (int)result;

        using var fetchCmd = new NpgsqlCommand("SELECT shipping_id FROM shipping WHERE tracking_number = @tracking_number", conn);
        fetchCmd.Parameters.AddWithValue("tracking_number", tracking_number);
        return (int)fetchCmd.ExecuteScalar();
        conn.Close();
    }
    }