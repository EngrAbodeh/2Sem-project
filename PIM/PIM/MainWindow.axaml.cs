using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Npgsql;
using System.Threading.Tasks;
using System.Xml;
using Avalonia.Interactivity;
using Avalonia.Controls.Shapes;
using Path = System.IO.Path;

namespace PIM
{


   
    
    public partial class MainWindow : Window, INotifyPropertyChanged // INotifyPropertyChanged interfacet gør at UI kan detecte ændringer og opdatere sig følgene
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

        
        
        
private async void OnShowcaseInformationClick(object sender, RoutedEventArgs e)
{
    //Gør dem read only
    this.FindControl<TextBox>("TextBoxShowName").IsReadOnly = true;
    this.FindControl<TextBox>("TextBoxShowManufacturer").IsReadOnly = true;
    this.FindControl<TextBox>("TextBoxShowRetailPrice").IsReadOnly = true;
    this.FindControl<TextBox>("TextBoxShowSalesPricVAT").IsReadOnly = true;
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
   
        using var command = new NpgsqlCommand("SELECT name, manufacturer, retail_price, sales_price_vat, sales_price, height, width, depth, weight, color, long_descr FROM productss WHERE sku = @sku", connection);
    
        command.Parameters.AddWithValue("@sku", productId);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            var a = reader.GetColumnSchema();
            this.FindControl<TextBox>("TextBoxShowName").Text = reader.GetString(0);
                this.FindControl<TextBox>("TextBoxShowManufacturer").Text = reader.GetString(1);
                var thisTextBoxShowRetailsPrice = this.FindControl<TextBox>("TextBoxShowRetailPrice").Text = reader.GetDecimal(2).ToString();
                this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text = reader.GetDecimal(3).ToString();
                var thisTextBoxShowSalesPrice = this.FindControl<TextBox>("TextBoxShowSalesPrice").Text =
                    reader.GetDecimal(3).ToString(); // husk den skal være generet, VAT * 0.8
                var thisTextBoxShowHeight = this.FindControl<TextBox>("TextBoxShowHeight").Text =
                    reader.GetDecimal(5).ToString();
                var thisTextBoxShowWidth =
                    this.FindControl<TextBox>("TextBoxShowWidth").Text = reader.GetDecimal(6).ToString();
                var thisTextBoxShowDepth =
                    this.FindControl<TextBox>("TextBoxShowDepth").Text = reader.GetDecimal(7).ToString();
                var thisTextBoxShowWeight = this.FindControl<TextBox>("TextBoxShowWeight").Text =
                    reader.GetDecimal(8).ToString();
                var thisTextBoxShowColor = this.FindControl<TextBox>("TextBoxShowColor").Text = reader.GetString(9);
                var thisTextBoxShowLongDesription =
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
        this.FindControl<TextBox>("TextBoxShowShowName").IsReadOnly = false;
        this.FindControl<TextBox>("TextBoxShowManufacturer").IsReadOnly = false;
        this.FindControl<TextBox>("TextBoxShowRetailPrice").IsReadOnly = false;
        this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").IsReadOnly = false;
        this.FindControl<TextBox>("TextBoxShowSalesPrice").IsReadOnly = false;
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
    string textBoxShowManufacturer = this.FindControl<TextBox>("TextBoxShowManufacturer").Text;
    var textBoxShowRetailPrice = this.FindControl<TextBox>("TextBoxShowRetailPrice").Text; // decimal
    var textBoxShowSalesPriceVat = this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text; // decimal
    var textBoxShowSalesPrice = this.FindControl<TextBox>("TextBoxShowSalesPrice").Text; // decimal
    var textBoxShowDepth = this.FindControl<TextBox>("TextBoxShowDepth").Text; // int
    var textBoxShowHeight = this.FindControl<TextBox>("TextBoxShowHeight").Text; // int
    var textBoxShowWidth = this.FindControl<TextBox>("TextBoxShowWidth").Text; // int
    var textBoxShowWeight = this.FindControl<TextBox>("TextBoxShowWeight").Text; // decimal
    string textBoxShowColor = this.FindControl<TextBox>("TextBoxShowColor").Text;
    string textBoxShowLongDescription = this.FindControl<TextBox>("TextBoxShowLongDescription").Text;
    
    var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer");
    
    
    if (textBoxShowName == null)
    {
        textBoxMessageDisplayer.Text = $"No information shown yet, \n cannot update product until there is information!";
    }
    else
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

        int productId;
        
         using var command = new NpgsqlCommand(@"UPDATE products 
                 SET name = aasd,
                     manufacturer = aasd,
                     retail_price = aasd,
                     sales_price_vat = aasd,
                     sales_price = aasd,
                     height = aasd,
                     width = aasd,
                     depth = aasd,
                     weight = aasd,
                     color = aasd,
                     long_descr = aasd,
                 WHERE sku= @productId", connection); 
        
         
         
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

        
        textBoxMessageDisplayer.Text = $"Product is updated. \n Friday more like FriYAYY :D";
    }

}


        public async Task InsertNumberAsync(int number)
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
        
        public async Task<List<int>> GetAllNumbersAsync()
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


}