using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Models;
public  class Product
{
    public string name;
    public string color;
    public string desc;
    public string shortDesc;
    public int[] size;
    public string manufacturer;
    public float retailPrice;
    public float priceExclVAT;
    public float priceInclVAT;
    public float weight;
    public List<string> categories;

    public Product(string name, string  color, string desc, string shortDesc, int[] size, string manufacturer, 
                   float retailPrice, float priceExclVAT, float priceInclVAT, float weight, List<string> categories)

    {
        this.name = name;
        this.color = color;
        this.desc = desc;
        this.shortDesc = shortDesc;
        this.size = size;
        this.manufacturer = manufacturer;
        this.retailPrice = retailPrice;
        this.priceExclVAT = priceExclVAT;
        this.priceInclVAT = priceInclVAT;
        this.weight = weight;
        this.categories = categories;
    }
}
