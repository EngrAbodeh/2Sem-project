using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PIM.Data;
using SHOP.Data;
using SHOP.Factories;
using SHOP.ViewModels.SubCategories;

namespace SHOP.ViewModels;

public partial class NavigationBarViewModel : ViewModelBase
{
    
    
    private readonly MainWindowViewModel _main;
    private PageFactory _pageFactory;

    public NavigationBarViewModel(MainWindowViewModel main)
    {
        _main = main;
    }




    [RelayCommand]
    private void GoHomeezezez() => _main.GoToHomeCommand.Execute(null);

    

    [RelayCommand] 
    private void GoToCart() => _main.NavigateToCart();
    
    [RelayCommand]
    private async Task SearchProduct(string productName)
    {
        var product = await ProductsAPI.FindProducts(null, productName);
        Console.WriteLine(product);
        _main.NavigateToProductCommand.Execute(product[0].sku);
    }
}