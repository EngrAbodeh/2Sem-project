using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

    //todo: under the Pair-programming: 
    // - do the logic and data context binding for the navigation bar
    // - right now the binding is done by binding to the MainWindow

    [RelayCommand] 
    private void GoToCart() => _main.NavigateToCart();
}