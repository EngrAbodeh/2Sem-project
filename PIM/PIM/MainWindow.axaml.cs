using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Npgsql;
using System.Threading.Tasks;
using System.Xml;
using Avalonia.Interactivity;
using Avalonia.Controls.Shapes;
using Avalonia.Media.Imaging;
using Path = System.IO.Path;

namespace PIM
{
    public partial class MainWindow : Window // INotifyPropertyChanged interfacet gør at UI kan detecte ændringer og opdatere sig følgene
    {
        
        
        public MainWindow()
        {
            InitializeComponent();
            UserCredentials.credentials = new UserCredentials(UserCredentials.filePath); // Initialize credentials in constructor
            UserCredentials.ConnectionString =
                $"Host=localhost;Port=5432;Username={UserCredentials.username};Password={UserCredentials.credentials.GetPassword(UserCredentials.username)};Database=postgres"; // Initialize credentials in constructor
        }
        
        public async Task<NpgsqlConnection> GetConnectionAsync()
        {
            var connection = new NpgsqlConnection(UserCredentials.ConnectionString);
            await connection.OpenAsync();
            return connection;
        }
        
        
// start Update Product
private async void OnShowcaseInformationClick(object sender, RoutedEventArgs e)
{
    //Gør dem read only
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
    
    var writeProductIdTextBox = this.FindControl<TextBox>("WriteProductIdTextBox"); // sku / productId textbox
    var sku = writeProductIdTextBox?.Text?.Trim(); // Vi laver textbox input om til variabel kaldt sku, ser bedre ud sådan i command, siden den hele code ville se lang ud inde i SQL Commanden vi laver. 
    var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer"); // defining TextBoxMessageDisplayer
    
    
    
    using var connection = await GetConnectionAsync(); // connection
    
   
    if (string.IsNullOrWhiteSpace(sku)) // ser hvis sku er empty
    {
        textBoxMessageDisplayer.Text = "ProductId is required"; // display message // den her message kommer ikke frem 
    }
    
    if (int.TryParse(sku, out int productId)) // ser hvis input er forkert format, hvis ikke er et tal.
    {
        
        // Query som fetcher alle product information
   
        using var command = new NpgsqlCommand("SELECT name, manufacturer, retail_price, sales_price_vat, sales_price, height, width, depth, weight, color, long_descr FROM products WHERE sku = @sku", connection);
    
        command.Parameters.AddWithValue("@sku", productId);

        using var reader = await command.ExecuteReaderAsync(); // kører commanden kun read operation

        if (await reader.ReadAsync())
        {
            
                this.FindControl<TextBox>("TextBoxShowName").Text = reader.GetString(0);
                this.FindControl<TextBox>("TextBoxShowManufacturer").Text = reader.GetString(1);
                this.FindControl<TextBox>("TextBoxShowRetailPrice").Text = reader.GetDecimal(2).ToString();
                this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text = reader.GetDecimal(3).ToString();
                this.FindControl<TextBox>("TextBoxShowSalesPrice").Text = reader.GetDecimal(3).ToString(); // husk den skal være generet, VAT * 0.8
                this.FindControl<TextBox>("TextBoxShowHeight").Text = reader.GetDecimal(5).ToString();
                this.FindControl<TextBox>("TextBoxShowWidth").Text = reader.GetDecimal(6).ToString();
                this.FindControl<TextBox>("TextBoxShowDepth").Text = reader.GetDecimal(7).ToString();
                this.FindControl<TextBox>("TextBoxShowWeight").Text = reader.GetDecimal(8).ToString();
                this.FindControl<TextBox>("TextBoxShowColor").Text = reader.GetString(9);
                this.FindControl<TextBox>("TextBoxShowLongDescription").Text = reader.GetString(10);
            
        }
      
        textBoxMessageDisplayer.Text = "Information shown, well done";
    }
    else // hvis productId / sku er forkert format
    {
        textBoxMessageDisplayer.Text = $"Incorrect input format,\nProductId is a number.";
    }
    
}

public async void OnUpdateProductClick(object sender, RoutedEventArgs e)
{
    var textBoxShowName = this.FindControl<TextBox>("TextBoxShowName");
    var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer");
    
    if (textBoxShowName.Text == null) // hvis der ikke er "Show Information" endnu
    {
        textBoxMessageDisplayer.Text = $"No information shown yet, \n cannot update product until there is information!";
    }
    else // hvis der er "Shown Information"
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


public async void OnSaveProductInformationClick(object sender, RoutedEventArgs e)
{
    using var connection = await GetConnectionAsync(); // connection
    
    string textBoxShowName = this.FindControl<TextBox>("TextBoxShowName").Text;
   
    var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer");
    
    
    if (textBoxShowName == null)
    {
        textBoxMessageDisplayer.Text = $"No information shown yet, \n cannot update product until there is information!";
    }
    else
    {
        var productId = this.FindControl<TextBox>("WriteProductIdTextBox").Text;
        
        
        //Gør dem read only
        this.FindControl<TextBox>("TextBoxShowName").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowManufacturer").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowRetailPrice").IsReadOnly = true; // decimal
        this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").IsReadOnly = true; // decimal
        this.FindControl<TextBox>("TextBoxShowHeight").IsReadOnly = true; // integer
        this.FindControl<TextBox>("TextBoxShowWidth").IsReadOnly = true; // integer
        this.FindControl<TextBox>("TextBoxShowDepth").IsReadOnly = true; // integer
        this.FindControl<TextBox>("TextBoxShowWeight").IsReadOnly = true; // decimal
        this.FindControl<TextBox>("TextBoxShowColor").IsReadOnly = true; 
        this.FindControl<TextBox>("TextBoxShowLongDescription").IsReadOnly = true;
        
        
        var name = this.FindControl<TextBox>("TextBoxShowName").Text;
        var manufacturer = this.FindControl<TextBox>("TextBoxShowManufacturer").Text;
        var retailPriceTextBox = this.FindControl<TextBox>("TextBoxShowRetailPrice").Text; // decimal
        var salesPriceVATTextBox = this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text; // decimal
        var heightTextBox = this.FindControl<TextBox>("TextBoxShowHeight").Text; // integer
        var widthTexbox = this.FindControl<TextBox>("TextBoxShowWidth").Text; // integer
        var depthTextBox = this.FindControl<TextBox>("TextBoxShowDepth").Text; // integer
        var weightTextBox = this.FindControl<TextBox>("TextBoxShowWeight").Text; // decimal
        var color = this.FindControl<TextBox>("TextBoxShowColor").Text;
        var longDescription = this.FindControl<TextBox>("TextBoxShowLongDescription").Text;
        
        //productId / sku af produktet
        int.TryParse(productId, out int sku);
        // converter datatyper som er non-string
        decimal.TryParse(retailPriceTextBox, out decimal retailPrice);
        decimal.TryParse(salesPriceVATTextBox, out decimal salesPriceVAT);
        int.TryParse(heightTextBox, out int height);
        int.TryParse(widthTexbox, out int width);
        int.TryParse(depthTextBox, out int depth);
        decimal.TryParse(weightTextBox, out decimal weight);
        
         using var command = new NpgsqlCommand(@"UPDATE products 
                 SET name = @name,
                     manufacturer = @manufacturer,
                     retail_price = @retailPrice,
                     sales_price_vat = @salesPriceVAT,
                     height = @height,
                     width = @width,
                     depth = @depth,
                     weight = @weight,
                     color = @color,
                     long_descr = @longDescription
                 WHERE sku= @sku", connection);
         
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
         
         await command.ExecuteNonQueryAsync(); // executer commanden, den her command bruges til commands som create, update, delete.
         
        //Gør dem empty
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

        
        textBoxMessageDisplayer.Text = $"Product:{productId} is updated. \nFriday? more like FriYAYY :D";
    }
    
    

}
// end Update Product








// picture Identifier
public async void ClickHandlerShowPicture(object sender, RoutedEventArgs e)
{
    
    IDamPictureProvider damPictureProvider = new ImageProvider();
    
    var writeProductIdPictureTextBox = this.FindControl<TextBox>("TextBoxWriteProductId"); // sku / productId textbox
    var sku = writeProductIdPictureTextBox?.Text?.Trim(); // Vi laver textbox input om til variabel kaldt sku, ser bedre ud sådan i command, siden den hele code ville se lang ud inde i SQL Commanden vi laver. 
    var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayerPicture"); // defining TextBoxMessageDisplayer
    
    
    
    using var connection = await GetConnectionAsync(); // connection
    
    if (string.IsNullOrWhiteSpace(sku)) // ser hvis sku er empty
    {
        textBoxMessageDisplayer.Text = "ProductId is required"; // display message // den her message kommer ikke frem 
    }
    if (int.TryParse(sku, out int productId)) // ser hvis input er forkert format, hvis ikke er et tal.
    {
        
        
        // Query som fetcher alle product information
        
        using var command = new NpgsqlCommand("SELECT name,  sales_price_vat, height, width, depth, weight, color FROM products WHERE sku = @sku", connection);
        command.Parameters.AddWithValue("@sku", productId);
        
        using var reader = await command.ExecuteReaderAsync(); // kører commanden kun read operation
        
        if (await reader.ReadAsync())
        {
                this.FindControl<TextBox>("TextBoxName").Text = reader.GetString(0);
                this.FindControl<TextBox>("TextBoxPrice").Text = reader.GetDecimal(1).ToString();
                this.FindControl<TextBox>("TextBoxHeight").Text = reader.GetDecimal(2).ToString();
                this.FindControl<TextBox>("TextBoxWidth").Text = reader.GetDecimal(3).ToString();
                this.FindControl<TextBox>("TextBoxDepth").Text = reader.GetDecimal(4).ToString();
                this.FindControl<TextBox>("TextBoxWeight").Text = reader.GetDecimal(5).ToString();
                this.FindControl<TextBox>("TextBoxColor").Text = reader.GetString(6);
                
                textBoxMessageDisplayer.Text = "Information Shown. Well Done!";
        }
       
        
        byte[] productImage = damPictureProvider.GetPicture(productId); // bruger interface metoden med parameter productId
        
        if (productImage != null && productImage.Length > 0)
        {
            using (var ms = new MemoryStream(productImage)) // kører en memorystream, en memory stream er næsten 
            {
                ms.Position = 0;
                
                Bitmap picture = new Avalonia.Media.Imaging.Bitmap(ms);
                this.FindControl<Image>("ProductImage").Source = picture; // man sætter image til at være en source
                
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
     
    }
}

