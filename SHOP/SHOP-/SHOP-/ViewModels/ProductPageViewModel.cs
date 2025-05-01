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
    
   
     private readonly MainWindowViewModel _main;
     
     [ObservableProperty] private int _quantity  = 20;
     

    [ObservableProperty]
    private ProductModel _product;

    public ProductPageViewModel(MainWindowViewModel main, int productId) : this()
    {
        _main = main;

        
    }
    public async Task LoadProductAsync(int productId)
    {
     var product = await ProductsAPI.GetProduct(productId);
     
      _product = new ProductModel(product.sku, product.name,product.manufacturer,product.priceExclVAT, product.priceInclVAT, product.color,product.shortDesc, product.desc, product.size,
       product.weight);

      
    }
    
}