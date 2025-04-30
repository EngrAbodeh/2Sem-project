using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Factories;
using SHOP.Models;
using SHOP.ViewModels.SubCategories;
using PIM.Data;

namespace SHOP.ViewModels;

public partial class ProductsPageViewModel() : PageViewModel(ApplicationPageNames.Products)
{
  //  private ProductsModel _productsModel;
   
    
        

    [ObservableProperty] private ObservableCollection<ProductModel> _productslist;

    
    
    private PageFactory _pageFactory;
    
    
    private readonly MainWindowViewModel _main;
    public string Category { get;}

    public ProductsPageViewModel(MainWindowViewModel main, string category) : this()
    {
        
        _main = main;
        Category = category;
        //_productsModel = new ProductsModel();
        /*
        
         {
             new ProductModel(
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
                 20),
             new ProductModel(
                 "223343431",
                 "Office Monitor",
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
                 20),
             new ProductModel(
                 "323343431",
                 "RGB Chair",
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
                 20)
         };

*/
 
    }
    
    [RelayCommand]
    public void GoBackHome()
    {
        _main.CurrentPage = new HomePageViewModel();  // this
    }
    
    [RelayCommand]
    public void GoToProductPage(string productId)
    {
        _main.NavigateToProduct(productId);
    }
    
    public async Task LoadProductsAsync()
    {
        var products = await ProductsAPI.FindProducts();

        _productslist = new ObservableCollection<ProductModel>();

        ProductModel pm;
        
        foreach (var product in products)
        {
             pm = new ProductModel(product.sku, product.name, product.priceInclVAT, product.size,
                product.weight, product.color, product.shortDesc);
             
             _productslist.Add(pm);
             
        }
        
        
        

        
        /*
          new ProductModel(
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
                 20)
         */
        Console.WriteLine("products loaded");
    }
    
    
    
}