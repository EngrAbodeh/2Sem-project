using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PIM.Data;
using SHOP.Data;
using SHOP.Models;

namespace SHOP.ViewModels;

public partial class ProductPageViewModel() : PageViewModel(ApplicationPageNames.Product)
{
    // shows one product! (item details)
    
    // private readonly ProductsPageViewModel _products;
     private readonly MainWindowViewModel _main;

   [ObservableProperty]
    private ProductModel _product;

    public ProductPageViewModel(MainWindowViewModel main, int productId) : this()
    {
        _main = main;
        //todo: grab the product from database, instead of hard-coding th mock up.
        /*_product = new ProductModel(
            "123343434",
           "Gaming Laptop",
             "Alienware",
             2000,
            1800,
             "Black",
             "Kskouuus.com",
             "This is a short description of the product.",
             "This is a long description of the product.",
             2,
             10,
             5,
           20);
           */
     
    }
    public async Task LoadProductAsync(int productId)
    {
     var product = await ProductsAPI.GetProduct(productId);
     
      _product = new ProductModel(product.sku, product.name,product.manufacturer,product.priceExclVAT, product.priceInclVAT, product.color,product.shortDesc, product.desc, product.size,
       product.weight);

      
    }
   
    

    
    
    
    


    

}