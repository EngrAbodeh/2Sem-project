using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Npgsql;
using PIM.Access.Queries;
using PIM.Data;
using PIM.Data.Queries;
using PIM.Models;

namespace PIM;

public partial class UpdateProductView : UserControl
{
    ProductsAPI productsAPI;    
    public UpdateProductView()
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
    // Vis produktinformation - Ramin
    public async void OnShowcaseInformationClick(object sender, RoutedEventArgs e)
    {
        //Gï¿½r dem read only
        this.FindControl<TextBox>("TextBoxShowName").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowManufacturer").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowRetailPrice").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowSalesPrice").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowHeight").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowWidth").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowDepth").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowWeight").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowColor").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowLongDescription").IsReadOnly = true;

        var writeProductIdTextBox = this.FindControl<TextBox>("WriteProductIdTextBox");
        var sku = writeProductIdTextBox?.Text?.Trim();
        var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer");

       // using var connection = await GetConnectionAsync();

        if (string.IsNullOrWhiteSpace(sku))
        {
            textBoxMessageDisplayer.Text = "ProductId is required";
            return;
        }

        if (int.TryParse(sku, out int productId))
        {
            
            
            /*
            using var command = new NpgsqlCommand(@"SELECT name, manufacturer, retail_price, sales_price_vat, sales_price,
                        height, width, depth, weight, color, long_descr FROM products WHERE sku = @sku", connection);
            command.Parameters.AddWithValue("@sku", productId);
            */
            
            
            DatabaseConnection connection = productsAPI.GetConnection();
            if (connection == null) 
            {
                throw new Exception("Cannot access method \"FindProducts\" without supplying DatabaseConnection first");
            }
            if (!connection.isConnected())
            {
                throw new Exception("Cannot access method \"FindProducts\" without starting DatabaseConnection first \n(Use method StartAsync)");
            }

            
            Dictionary<string, object?> param = new Dictionary<string, object?>(){
                { "@sku", productId} };
            GetEditableQuery getEditableQuery = new GetEditableQuery(param);
            List<ProductEditable> productList = await connection.ExecuteQueryAsync<ProductEditable>(getEditableQuery);
            ProductEditable product = productList[0];
            
            

            this.FindControl<TextBox>("TextBoxShowName").Text = product.name;
            this.FindControl<TextBox>("TextBoxShowManufacturer").Text = product.manufacturer;
            this.FindControl<TextBox>("TextBoxShowRetailPrice").Text = product.retailPrice.ToString();
            this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text = product.priceInclVAT.ToString();
            this.FindControl<TextBox>("TextBoxShowSalesPrice").Text = product.priceExclVAT.ToString();
            this.FindControl<TextBox>("TextBoxShowHeight").Text = product.size[0].ToString();
            this.FindControl<TextBox>("TextBoxShowWidth").Text = product.size[1].ToString();
            this.FindControl<TextBox>("TextBoxShowDepth").Text = product.size[2].ToString();
            this.FindControl<TextBox>("TextBoxShowWeight").Text = product.weight.ToString();
            this.FindControl<TextBox>("TextBoxShowColor").Text = product.color;
            this.FindControl<TextBox>("TextBoxShowLongDescription").Text = product.desc;
                
            
            
            textBoxMessageDisplayer.Text = "Information shown";
        }
        else
        {
            textBoxMessageDisplayer.Text = $"Incorrect input format,\nProductId is a number.";
        }
    }

    // Rediger produktinformation - Ramin
    public async void OnUpdateProductClick(object sender, RoutedEventArgs e)
    {
        var textBoxShowName = this.FindControl<TextBox>("TextBoxShowName");
        var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer");

        if (textBoxShowName.Text == null)
        {
            textBoxMessageDisplayer.Text = $"No information shown yet, \n cannot update product until there is information!";
        }
        else
        {
            textBoxShowName.IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowManufacturer").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowRetailPrice").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowHeight").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowWidth").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowDepth").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowWeight").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowColor").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowLongDescription").IsReadOnly = false;

            textBoxMessageDisplayer.Text = "Product Info is editable";
        }
    }
    
    // Gem redigeret produktinformation - Ramin
    public async void OnSaveProductInformationClick(object sender, RoutedEventArgs e)
    {
        

        var productId = this.FindControl<TextBox>("WriteProductIdTextBox").Text;
        var name = this.FindControl<TextBox>("TextBoxShowName").Text;
        var manufacturer = this.FindControl<TextBox>("TextBoxShowManufacturer").Text;
        var retailPriceTextBox = this.FindControl<TextBox>("TextBoxShowRetailPrice").Text;
        var salesPriceVATTextBox = this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text;
        var heightTextBox = this.FindControl<TextBox>("TextBoxShowHeight").Text;
        var widthTexbox = this.FindControl<TextBox>("TextBoxShowWidth").Text;
        var depthTextBox = this.FindControl<TextBox>("TextBoxShowDepth").Text;
        var weightTextBox = this.FindControl<TextBox>("TextBoxShowWeight").Text;
        var color = this.FindControl<TextBox>("TextBoxShowColor").Text;
        var longDescription = this.FindControl<TextBox>("TextBoxShowLongDescription").Text;

        
        
        
        int.TryParse(productId, out int sku);
        decimal.TryParse(retailPriceTextBox, out decimal retailPrice);
        decimal.TryParse(salesPriceVATTextBox, out decimal salesPriceVAT);
        int.TryParse(heightTextBox, out int height);
        int.TryParse(widthTexbox, out int width);
        int.TryParse(depthTextBox, out int depth);
        decimal.TryParse(weightTextBox, out decimal weight);
        
        DatabaseConnection connection = productsAPI.GetConnection();
        if (connection == null) 
        {
            throw new Exception("Cannot access method \"FindProducts\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected())
        {
            throw new Exception("Cannot access method \"FindProducts\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

            
        Dictionary<string, object?> param = new Dictionary<string, object?>(){
            { "@sku", sku}, 
            { "@name", name}, 
            { "@manufacturer", manufacturer}, 
            { "@retailPrice", retailPrice}, 
            { "@salesPriceVAT", salesPriceVAT}, 
            { "@height", height}, 
            { "@width", width}, 
            { "@depth", depth}, 
            { "@weight", weight}, 
            { "@color", color},
            { "@longDescription", longDescription} };
        UpdateProductQuery UpdateProductQuery = new UpdateProductQuery(param);
        await connection.ExecuteQueryAsync(UpdateProductQuery);
        
        
/*
        command.Parameters.AddWithValue("@sku", sku);
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@manufacturer", manufacturer);
        command.Parameters.AddWithValue("@retailPrice", retailPrice);
        command.Parameters.AddWithValue("@salesPriceVAT", salesPriceVAT);
        command.Parameters.AddWithValue("@height", height);
        command.Parameters.AddWithValue("@width", width);
        command.Parameters.AddWithValue("@depth", depth);
        command.Parameters.AddWithValue("@weight", weight);
        command.Parameters.AddWithValue("@color", color);
        command.Parameters.AddWithValue("@longDescription", longDescription);

        await command.ExecuteNonQueryAsync();
*/


        this.FindControl<TextBox>("TextBoxShowName").Text = null;
        this.FindControl<TextBox>("TextBoxShowManufacturer").Text = null;
        this.FindControl<TextBox>("TextBoxShowRetailPrice").Text = null;
        this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text = null;
        this.FindControl<TextBox>("TextBoxShowSalesPrice").Text = null;
        this.FindControl<TextBox>("TextBoxShowHeight").Text = null;
        this.FindControl<TextBox>("TextBoxShowWidth").Text = null;
        this.FindControl<TextBox>("TextBoxShowDepth").Text = null;
        this.FindControl<TextBox>("TextBoxShowWeight").Text = null;
        this.FindControl<TextBox>("TextBoxShowColor").Text = null;
        this.FindControl<TextBox>("TextBoxShowLongDescription").Text = null;

        var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer");
        textBoxMessageDisplayer.Text = $"Product:{productId} is updated.";
    }
}