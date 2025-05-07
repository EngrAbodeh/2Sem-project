using System;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia.Data.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Factories;
using SHOP.Interfaces;
using SHOP.Services;
using SHOP.ViewModels.SubCategories;

namespace SHOP.ViewModels;

public partial class MainWindowViewModel: ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage;
    
    private PageFactory _pageFactory;

    public ICartService _cartService;
    
    public NavigationBarViewModel NavigationBarVm { get; } // Public property
    
  
    
    /*
     * the dialog stuff:
     */
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDialogActive))]
    private bool _isDialogOverlayVisible;

    public bool IsDialogActive => IsDialogOverlayVisible && CurrentDialog != null;
    
    [ObservableProperty]
    private DialogViewModel _currentDialog;


    public async Task ShowDialogAsync(DialogViewModel dialogVm)
    {
        CurrentDialog = dialogVm;
        IsDialogOverlayVisible = true;

        if (CurrentDialog != null)
        {
            await CurrentDialog.WaitAsync(); // Wait for dialog completion
        }
    }

    public MainWindowViewModel(PageFactory pageFactory, ICartService cartService)
    {
        _pageFactory= pageFactory;
        NavigationBarVm = new NavigationBarViewModel(this, cartService);
        CurrentPage = new HomePageViewModel(this);
        _cartService = cartService;

    }
    
    public async Task NavigateToCart() 
    {
        var vm = new CartViewModel(this, _cartService);
        await vm.LoadProductsAsync();        
        CurrentPage = new CartViewModel(this, _cartService);
        
    }
    
    
    [RelayCommand]
    public async Task NavigateToProduct(int productId) 
    {
        var vm  = new ProductPageViewModel(this, _cartService, productId);
        await vm.LoadProductAsync(productId);
        CurrentPage = vm;
    }
    
    [RelayCommand]
    public void GoToHome() => CurrentPage =_pageFactory.GetPageViewModel(ApplicationPageNames.Home);
    
    [RelayCommand]
    public async Task  NavigateToProducts(string category)
    {
        var vm  = new ProductsPageViewModel(this, category, _cartService);
        await vm.LoadProductsAsync();
        CurrentPage = vm;
    }
    
    
}