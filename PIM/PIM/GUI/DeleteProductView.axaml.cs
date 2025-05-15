using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Npgsql;
using PIM.Data;

namespace PIM;

public partial class DeleteProductView : UserControl
{
    public DeleteProductView()
    {
        InitializeComponent();
    }
    ProductsAPI productsAPI;
    
    public static async Task<NpgsqlConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(UserCredentials.ConnectionString);
        await connection.OpenAsync();
        return connection;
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
        
        Console.WriteLine(Delid.Text);
        await productsAPI.DeleteProductById(Int32.Parse(Delid.Text));        
        DelGUIReset();
    }

    private void CancelDelete(object? sender, RoutedEventArgs e)
    {
        DelGUIReset();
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
}