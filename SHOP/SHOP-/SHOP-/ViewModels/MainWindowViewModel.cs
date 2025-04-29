using System;
using System.Globalization;
using Avalonia.Data.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Factories;
using SHOP.ViewModels.SubCategories;

namespace SHOP.ViewModels;

public partial class MainWindowViewModel: ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage;
    
    private PageFactory _pageFactory;
    
    public NavigationBarViewModel NavigationBarVm { get; } // Public property
    
  
    
    

    public MainWindowViewModel(PageFactory pageFactory)
    {
        _pageFactory= pageFactory;
        NavigationBarVm = new NavigationBarViewModel(this);
        CurrentPage = new HomePageViewModel(this);

    }
    
    public void NavigateToCart() 
    {
        CurrentPage = new CartViewModel(this);
    }
    
    
    public void NavigateToProduct(string productId) 
    {
        CurrentPage = new ProductPageViewModel(this, productId);
        
    }
    
    [RelayCommand]
    public void GoToHome() => CurrentPage =_pageFactory.GetPageViewModel(ApplicationPageNames.Home);
    
    [RelayCommand]
    public void NavigateToProducts(string category)
    {
        CurrentPage = new ProductsPageViewModel(this, category);
    }
    
    
}