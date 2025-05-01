namespace OMSAvaloniaApplication.Access
{
        private int InsertZIP(string country, string city, int zip_code)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        int zip_id;

        using (var cmd = new NpgsqlCommand(@"
        INSERT INTO zip (country, city, zip_code)
        VALUES (@country, @city, @zip_code)
        ON CONFLICT (zip_code, city, country) DO NOTHING
        RETURNING id", conn))
        {
            cmd.Parameters.AddWithValue("country", country);
            cmd.Parameters.AddWithValue("city", city);
            cmd.Parameters.AddWithValue("zip_code", zip_code);

            var result = cmd.ExecuteScalar();
            if (result != null)
            {
                zip_id = (int)result;
            }
            else
            {
                using var fetchCmd = new NpgsqlCommand(@"
                SELECT id FROM zip 
                WHERE country = @country AND city = @city AND zip_code = @zip_code", conn);
                fetchCmd.Parameters.AddWithValue("country", country);
                fetchCmd.Parameters.AddWithValue("city", city);
                fetchCmd.Parameters.AddWithValue("zip_code", zip_code);
                zip_id = (int)fetchCmd.ExecuteScalar();
            }
        }

        return zip_id;
        conn.Close();
    }