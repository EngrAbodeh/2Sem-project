using PIM.Access.Queries;

namespace PIM.Models;

public class GetAllProducts
{
    public int Sku { get; set; }
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public float PriceInclVAT { get; set; }
    
    public bool IsSelected { get; set; }
    

    public GetAllProducts(
        int sku,
        string name,
        string manufacturer,
        float priceInclVAT,
        bool isSelected

    )

    {
        Sku = sku;
        Name = name;
        Manufacturer = manufacturer;
        PriceInclVAT = priceInclVAT;
        IsSelected = isSelected;
    }
}
