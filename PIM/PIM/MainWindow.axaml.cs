using Avalonia.Controls;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace PIM;
using PIM;  


public partial class MainWindow : Window
{
    

    public MainWindow()
    {
        InitializeComponent();
        UserCredentials.credentials = new UserCredentials(UserCredentials.filePath); // Initialize credentials in constructor
        UserCredentials.ConnectionString =
            $"Host=localhost;Port=5432;Username={UserCredentials.username};Password={UserCredentials.credentials.GetPassword(UserCredentials.username)};Database=postgres"; // Initialize credentials in constructor
        

    }
    public static async Task<NpgsqlConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(UserCredentials.ConnectionString);
        await connection.OpenAsync();
        return connection;
    }
    public static async Task InsertNumberAsync(int number)
    {
        using var connection = await GetConnectionAsync();
        using var command = new NpgsqlCommand("INSERT INTO numbers (number) VALUES (@num)", connection);
        command.Parameters.AddWithValue("@num", number);
        await command.ExecuteNonQueryAsync();
    }
    //private async void Button_Click(object sender, EventArgs e)
    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        int numberToInsert = Int32.Parse(input.Text);
        await InsertNumberAsync(numberToInsert);
        Console.WriteLine($"Inserted: {numberToInsert}");
        var numbers = await GetAllNumbersAsync();
        output.Text = ("Retrieved numbers: \n" + string.Join(",\n", numbers));
    }
    public static async Task<List<int>> GetAllNumbersAsync()
    {
        var numbers = new List<int>();

        using var connection = await GetConnectionAsync();
        using var command = new NpgsqlCommand("SELECT number FROM numbers", connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            numbers.Add(reader.GetInt32(0));
        }

        return numbers;
    }


}