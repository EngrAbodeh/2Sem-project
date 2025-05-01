    namespace OMSAvaloniaApplication.Access
    {
    private int InsertSupplier(string name)
    {
        const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        using var cmd = new NpgsqlCommand(@"
        INSERT INTO supplier (name)
        VALUES (@name)
        ON CONFLICT (name) DO NOTHING
        RETURNING supplier_id", conn);

        cmd.Parameters.AddWithValue("name", name);

        var result = cmd.ExecuteScalar();
        if (result != null)
            return (int)result;

        using var fetchCmd = new NpgsqlCommand("SELECT supplier_id FROM supplier WHERE name = @name", conn);
        fetchCmd.Parameters.AddWithValue("name", name);
        return (int)fetchCmd.ExecuteScalar();
        conn.Close();
    }
    }