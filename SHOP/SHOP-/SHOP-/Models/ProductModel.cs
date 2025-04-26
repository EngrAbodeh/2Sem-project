using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SHOP.Models;

public class ProductModel
{
    // properties of a product
    
    // fetch product's details from PIM:
    public string SKU { get; set; }
    public string Name { get; set;}
    public string Manufacturer { get; set; }
    public decimal RetailPrice { get; set; }
    
    public decimal SalesPrice { get; set; } 
    public string Color { get; set; }
    public string? ImageUrl { get; set; }
    
    //fetch the product's description from PIM:
    public string ShortDescription { get; set; }
    public string LongDescription { get; set; }

    // fetch the product's dimensions from PIM:
    public int Height { get; set; }
    public int Width { get; set; }
    public int Depth { get; set; }
    public decimal Weight { get; set; }

  
    public ProductModel(string sku, string name, string manufacturer, decimal retailPrice, decimal salesPrice, string color, string? imageUrl, string shortDescription, string longDescription, int height, int width, int depth, decimal weight)
    {
        this.SKU = sku;
        this.Name = name;
        this.Manufacturer = manufacturer;
        this.RetailPrice = retailPrice;
        this.SalesPrice = salesPrice ;
        this.Color = color;
        this.ImageUrl = imageUrl;
        this.ShortDescription = shortDescription;
        this.LongDescription = longDescription;
        this.Height = height;
        this.Width = width;
        this.Depth = depth;
        this.Weight = weight;
    }
    
    
    public async Task LoadProductAsync(int sku)
    {
        // Fetch the product (you may need to add a new query to PIM API for single-product-by-sku if not existing)
       
#warning Uncomment the product fetching lines once Shop and PIM branches are merged.

        /*var products = await ProductsAPI.FindProducts(); // This gets all, you'll want to filter or create a single-fetch method
        var product = products.FirstOrDefault(p => p.SKU == sku);
        if (product == null)
            return;

        // Assign values (this auto-updates the UI if you're using [ObservableProperty])
        Name = product.Name;
        Manufacturer = product.Manufacturer;
        RetailPrice = product.RetailPrice;
        SalesPrice = product.SalesPrice;
        Color = product.Color;
        ImageUrl = product.MainImagePath;
        ShortDescription = product.ShortDescription;
        LongDescription = product.LongDescription;
        Height = product.Height;
        Width = product.Width;
        Depth = product.Depth;
        Weight = product.Weight;
        */
    }
    
    
    // fetch the product's pictures from DAM:
    
    public string Filename { get; set; }
    public string Path { get; set; }
    
#warning the path should be adjusted based on the actual local storage path. And uncomment the lines below when DAM and SHOP branches are merged.
    /*
    public string FullImagePath => $"/full/path/to/DAM/root{Path}";

    [ObservableProperty] private ObservableCollection<string> _imagePaths = new();

    public async Task LoadImagesForProductAsync(string productName)
    {
        ImagePaths.Clear(); // clear the previous state

        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        
        var cmd = new NpgsqlCommand(@"
        SELECT path 
        FROM products 
        WHERE filename ILIKE @filename
    ", conn);
        cmd.Parameters.AddWithValue("filename", $"%{productName.Replace(" ", "_")}%");

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            string relativePath = reader.GetString(0);
            string fullPath = Path.Combine("/absolute/path/to/media", relativePath.TrimStart('/'));
            ImagePaths.Add(fullPath);
        }
    }
*/
}