using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Factories;
using SHOP.Models;
using SHOP.ViewModels.SubCategories;

namespace SHOP.ViewModels;

public partial class ProductsPageViewModel() : PageViewModel(ApplicationPageNames.Products)
{
    private ProductsModel _productsModel;
   
    
        

    [ObservableProperty] private ObservableCollection<ProductModel> _productslist;

    
    
    private PageFactory _pageFactory;
    
    
    private readonly MainWindowViewModel _main;
    public string Category { get;}

    public ProductsPageViewModel(MainWindowViewModel main, string category) : this()
    {
        _main = main;
        Category = category;
        _productsModel = new ProductsModel();
        _productslist = new ObservableCollection<ProductModel> (_productsModel.GetSampleProducts());
        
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
    
    
}