   namespace OMSAvaloniaApplication.Access
   {
    public int InsertProduct(string product_name, string category, string description, decimal price, int stock_quantity, int supplier_id)
    {
        const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        using var cmd = new NpgsqlCommand(@"
        INSERT INTO product (name, category, description, price, stock_quantity, supplier_id) 
        VALUES (@name, @category, @description, @price, @stock_quantity, @supplier_id) 
        RETURNING product_id", conn);

        cmd.Parameters.AddWithValue("name", product_name);
        cmd.Parameters.AddWithValue("category", category);
        cmd.Parameters.AddWithValue("description", description);
        cmd.Parameters.AddWithValue("price", price);
        cmd.Parameters.AddWithValue("stock_quantity", stock_quantity);
        cmd.Parameters.AddWithValue("supplier_id", supplier_id);

        return (int)cmd.ExecuteScalar();
        conn.Close();
    }
   }