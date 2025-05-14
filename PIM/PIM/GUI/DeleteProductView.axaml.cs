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
    //Creates instance of API
    private ProductsAPI productsAPI;
    public DeleteProductView()
    {
        InitializeComponent();
        productsAPI = ProductsAPI.GetProductAPI(); //Use singleton API
    }
    
    //Establish Connection to Database
    public static async Task<NpgsqlConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(UserCredentials.ConnectionString);
        await connection.OpenAsync();
        return connection;
    }
    
    //Finds product with chosen SKU
    private async void DelPickerClickHandler(object? sender, RoutedEventArgs e)
    {
        int id;
        try
        {
            id = Int32.Parse(Delid.Text);

            //Finds the chosen product
            var product =
                await productsAPI.GetProduct(id); //product is a list containing products as an instance of ProductFull

            //Changes GUI visibilities
            Delid.IsVisible = false;
            DelPicker.IsVisible = false;
            DelDesc.IsVisible = true;
            DelConfirm.IsVisible = true;
            DelCancel.IsVisible = true;

            //Display information to user
            string? productName = product.name;
            DelTitle.Text = productName;
            DelExceptionTextBlock.Text = "";
        }
        catch (FormatException) //Ensures user has chosen an integer within the valid range
        {
            //Choose valid SKU
            DelExceptionTextBlock.Text = "Please enter a valid number";
            DelGUIReset();
        }
        catch (ArgumentOutOfRangeException) //If no product has the chosen sku this error will occur
        {
            //Product does not exist
            DelExceptionTextBlock.Text = "Unable to find product with chosen SKU";
            DelGUIReset();
        }
        catch (Exception) //Other errors will be caught here
        {
            //Unknown error
            DelExceptionTextBlock.Text = "Deletion request failed";
            DelGUIReset();
        }
    }

    private void DelGUIReset() //Is called to reset GUI elements to initial values
    {
        DelTitle.Text = "Insert SKU to choose product";
        Delid.IsVisible = true;
        DelPicker.IsVisible = true;
        DelDesc.IsVisible = false;
        DelConfirm.IsVisible = false;
        DelCancel.IsVisible = false;
        Delid.Text = "";
    }

    private async void ConfirmDelete(object? sender, RoutedEventArgs e) //When user presses yes to the chosen product. Deletes product and resets GUI
    {
        
        Console.WriteLine(Delid.Text);
        int sku = Int32.Parse(Delid.Text);
        await productsAPI.DeleteProductById(sku);        
        DelGUIReset();
    }

    private void CancelDelete(object? sender, RoutedEventArgs e) //Resets Deletion Tab
    {
        DelGUIReset();
    }
}