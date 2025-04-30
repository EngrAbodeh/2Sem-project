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
    public float RetailPrice { get; set; }
    
    public float SalesPrice { get; set; } 
    public string Color { get; set; }
    public string? ImageUrl { get; set; }
    
    //fetch the product's description from PIM:
    public string ShortDescription { get; set; }
    public string LongDescription { get; set; }

    // fetch the product's dimensions from PIM:
    public int Height { get; set; }
    public int Width { get; set; }
    public int Depth { get; set; }
    public float Weight { get; set; }

    // the constructor that fetches the full product's details from PIM:'
    public ProductModel(string sku, string name, string manufacturer, float retailPrice, float salesPrice, string color, string? imageUrl, string shortDescription, string longDescription, int height, int width, int depth, float weight)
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
    
    // fetch the Display product details from PIM:'
    public ProductModel(
        int sku,
        string name,
        float priceInclVAT,
        int[] size,
        float weight,
        string color,
        string shortDesc
    )
    {
        this.SKU = sku.ToString();
        this.Name = name;
        this.SalesPrice = priceInclVAT;
        this.Height = size[0];
        this.Width = size[1];
        this.Depth = size[2];
        this.Weight = weight;
        this.Color = color;
        this.ShortDescription = shortDesc;
        
        
    }
}