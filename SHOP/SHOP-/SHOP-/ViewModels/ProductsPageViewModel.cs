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
    }
    
    [RelayCommand]
    public void GoBackHome()
    {
        _main.CurrentPage = new HomePageViewModel();  // this
    }
    
    [RelayCommand]
    public void GoToProductPage(int productId)
    {
        _main.NavigateToProductCommand.Execute(productId);
    }
    
    public async Task LoadProductsAsync()
    {
        var products = await ProductsAPI.FindProducts(Category);

        _productslist = new ObservableCollection<ProductModel>();

        ProductModel pm;
        
        foreach (var product in products)
        {
             pm = new ProductModel(product.sku, product.name, product.priceInclVAT, product.size,
                product.weight, product.color, product.shortDesc);
             
             _productslist.Add(pm);
             
        }
       
    }
    
    
    
}