using System;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia.Data.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Factories;
using SHOP.Services;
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
    
    
    [RelayCommand]
    public async Task NavigateToProduct(int productId) 
    {
        var vm  = new ProductPageViewModel(this,new CartService() , productId);
        await vm.LoadProductAsync(productId);
        CurrentPage = vm;
    }
    
    [RelayCommand]
    public void GoToHome() => CurrentPage =_pageFactory.GetPageViewModel(ApplicationPageNames.Home);
    
    [RelayCommand]
    public async Task  NavigateToProducts(string category)
    {
        var vm  = new ProductsPageViewModel(this, category);
        await vm.LoadProductsAsync();
        CurrentPage = vm;
    }
    
    
}