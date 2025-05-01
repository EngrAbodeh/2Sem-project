namespace OMSAvaloniaApplication.Access
{
private int InsertShippingOption(string delivery_option, decimal delivery_price)
{
    const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
    using var conn = new NpgsqlConnection(connString);
    conn.Open();

    using var cmd = new NpgsqlCommand(@"
    INSERT INTO shipping_options (delivery_option, price) 
    VALUES (@delivery_option, @price) RETURNING id", conn);

    cmd.Parameters.AddWithValue("delivery_option", delivery_option);
    cmd.Parameters.AddWithValue("price", delivery_price);

    return (int)cmd.ExecuteScalar();
    conn.close();
}
}