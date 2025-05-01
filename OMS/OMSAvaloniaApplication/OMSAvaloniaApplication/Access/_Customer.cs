    namespace OMSAvaloniaApplication.Access
    {
    private int InsertCustomer(string first_name, string last_name, string email, int phone_number, string address, int zip_id)
    {
     using var conn = new NpgsqlConnection(connString);
        conn.Open();

        using var cmd = new NpgsqlCommand(@"
        INSERT INTO customer (first_name, last_name, email, phone_number, address, zip_id) 
        VALUES (@first_name, @last_name, @email, @phone_number, @address, @zip_id)
        RETURNING customer_id", conn);

        cmd.Parameters.AddWithValue("first_name", first_name);
        cmd.Parameters.AddWithValue("last_name", last_name);
        cmd.Parameters.AddWithValue("email", email);
        cmd.Parameters.AddWithValue("phone_number", phone_number);
        cmd.Parameters.AddWithValue("address", address);
        cmd.Parameters.AddWithValue("zip_id", zip_id);

        return (int)cmd.ExecuteScalar();
        conn.Close();
    }
    }