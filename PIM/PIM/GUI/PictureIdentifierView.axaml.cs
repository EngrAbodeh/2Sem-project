using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Npgsql;
using PIM.Access.Queries;
using PIM.Data;
using PIM.Data.Queries;
using PIM.Models;

namespace PIM;

public partial class PictureIdentifierView : UserControl
{
    ProductsAPI productsAPI; 
    public PictureIdentifierView()
    {
        InitializeComponent();
        productsAPI = ProductsAPI.GetProductAPI();
    }
    
    public static async Task<NpgsqlConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(UserCredentials.ConnectionString);
        await connection.OpenAsync();
        return connection;
    }
    
    public async void ClickHandlerShowPicture(object sender, RoutedEventArgs e)
{
    
    IDamPictureProvider damPictureProvider = new ImageProvider();
    
    var writeProductIdPictureTextBox = this.FindControl<TextBox>("TextBoxWriteProductId"); // sku / productId textbox
    var sku = writeProductIdPictureTextBox?.Text?.Trim(); // The input from textbox is put into a variable called sku, is trimmed
    var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayerPicture"); // defining TextBoxMessageDisplayer

    try
    {
        
        if (string.IsNullOrWhiteSpace(sku)) // Checks if sku is empty
        {
            textBoxMessageDisplayer.Text =
                "ProductId is required"; // display message if sku is empty
        }

        if (int.TryParse(sku, out int productId)) // checks if input is incorrect format, if its not a number
        {

            DatabaseConnection connection = productsAPI.GetConnection();
            if (connection == null)
            {
                throw new Exception("Cannot access method \"FindProducts\" without supplying DatabaseConnection first");
            }

            if (!connection.isConnected())
            {
                throw new Exception(
                    "Cannot access method \"FindProducts\" without starting DatabaseConnection first \n(Use method StartAsync)");
            }


            Dictionary<string, object?> param = new Dictionary<string, object?>()
            {
                { "@sku", productId }
            };
            GetPictureInformationQuery getEditableQuery = new GetPictureInformationQuery(param);
            List<PictureIdentifier> productList =
                await connection.ExecuteQueryAsync<PictureIdentifier>(getEditableQuery);
            PictureIdentifier product = productList[0];

            this.FindControl<TextBox>("TextBoxName").Text = product.name;
            this.FindControl<TextBox>("TextBoxPrice").Text = product.priceInclVAT.ToString();
            this.FindControl<TextBox>("TextBoxHeight").Text = product.size[0].ToString();
            this.FindControl<TextBox>("TextBoxWidth").Text = product.size[1].ToString();
            this.FindControl<TextBox>("TextBoxDepth").Text = product.size[2].ToString();
            this.FindControl<TextBox>("TextBoxWeight").Text = product.weight.ToString();
            this.FindControl<TextBox>("TextBoxColor").Text = product.color;

            textBoxMessageDisplayer.Text = "Information Shown. Well Done!";



            byte[] productImage =
                damPictureProvider.GetPicture(productId); // using interface method with parameter productId
                                                          

            if (productImage != null && productImage.Length > 0)
            {
                using (var ms = new MemoryStream(productImage)) // runs a memorystream
                {
                    ms.Position = 0;

                    Bitmap picture = new Avalonia.Media.Imaging.Bitmap(ms);
                    this.FindControl<Image>("ProductImage").Source = picture; // setting the picture into a soruce

                    textBoxMessageDisplayer.Text += "\nPicture Shown. Well Done!";

                }

            }
            else
            {
                textBoxMessageDisplayer.Text += "\nNo image found!";
            }


        }
        else // hvis productId / sku er forkert format
        {
            textBoxMessageDisplayer.Text = $"Incorrect input format,\nProductId is a number.";
        }
    }
    catch
    {
        textBoxMessageDisplayer.Text = $"Not a product in the database";
    }

}
}