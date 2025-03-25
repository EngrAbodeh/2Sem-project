using Avalonia.Controls;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Interactivity;
using PIM.Data;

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


    private async Task<Dictionary<int, string>> FindProductById(int id) //Uses SKU to find product
    {
        Dictionary<int, string> product = new Dictionary<int, string>();
        
        using var connection = await GetConnectionAsync();
        using var command = new NpgsqlCommand("SELECT * FROM products WHERE sku = (@id)", connection);
        command.Parameters.AddWithValue("@id", id);
        
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            product.Add(reader.GetInt32(0), reader.GetString(1));
        }

        return product;
    }
    
    private async void DelPickerClickHandler(object? sender, RoutedEventArgs e)
    {

        int id;

        try
        {
            id = Int32.Parse(Delid.Text);

            //Finds the chosen product
            Dictionary<int, string> product = await FindProductById(id);

            //Changes GUI visibilities
            Delid.IsVisible = false;
            DelPicker.IsVisible = false;
            DelDesc.IsVisible = true;
            DelProductDisplay.IsVisible = true;
            DelConfirm.IsVisible = true;
            DelCancel.IsVisible = true;

            //Display information to user
            string? productName = product[id];
            DelProductDisplay.Text = productName;
            DelExceptionTextBlock.Text = "";
        }
        catch (FormatException)
        {
            //Choose valid SKU
            DelExceptionTextBlock.Text = "Please enter a valid number";
            DelGUIReset();
        }
        catch (KeyNotFoundException)
        {
            //Product does not exist
            DelExceptionTextBlock.Text = "Unable to find product";
            DelGUIReset();
        }
        catch (Exception)
        {
            //Unknown error
            DelExceptionTextBlock.Text = "Deletion request failed";
            DelGUIReset();
        } 
    }

    private void DelGUIReset()
    {
        Delid.IsVisible = true;
        DelPicker.IsVisible = true;
        DelDesc.IsVisible = false;
        DelProductDisplay.IsVisible = false;
        DelConfirm.IsVisible = false;
        DelCancel.IsVisible = false;
        Delid.Text = "";
    }

    private async void ConfirmDelete(object? sender, RoutedEventArgs e)
    {
        DatabaseConnection? connection = new DatabaseConnection(UserCredentials.ConnectionString);
        await connection.StartAsync();
        ProductsAPI.SetConnection(connection);
        
            Console.WriteLine(Delid.Text);
            await ProductsAPI.DeleteProductById(Int32.Parse(Delid.Text));
            
        connection.StopAsync();
        
        DelGUIReset();
    }

    private void CancelDelete(object? sender, RoutedEventArgs e)
    {
        DelGUIReset();
    }
}