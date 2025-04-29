using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

    public ProductPageViewModel(MainWindowViewModel main, string productId) : this()
    {
        _main = main;
        //todo: grab the product from database, instead of hard-coding th mock up.
        _product = new ProductModel(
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
    }
   


    
     // public string Dimensions => $"{height} x {width} x {depth} cm";
    
    


    

}