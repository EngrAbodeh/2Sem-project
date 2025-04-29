using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Factories;
using SHOP.ViewModels.SubCategories;

namespace SHOP.ViewModels;

public partial class ProductsPageViewModel() : PageViewModel(ApplicationPageNames.Products)
{
    
    
    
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
    public void GoToProductPage()
    {
        _main.NavigateToProduct();
    }
    
    
}