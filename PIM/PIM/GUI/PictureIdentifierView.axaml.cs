using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Npgsql;

namespace PIM;

public partial class PictureIdentifierView : UserControl
{
    public PictureIdentifierView()
    {
        InitializeComponent();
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