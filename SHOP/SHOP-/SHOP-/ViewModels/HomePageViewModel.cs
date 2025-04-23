using CommunityToolkit.Mvvm.Input;
using SHOP.Data;

namespace SHOP.ViewModels;

public partial class HomePageViewModel() : PageViewModel(ApplicationPageNames.Home)
{
    private readonly MainWindowViewModel _main;
    
    public HomePageViewModel(MainWindowViewModel main) : this()
    {
        _main = main;
    }

    [RelayCommand]

    public void GoToProductsPage(string category)
    {
        _main.NavigateToProducts(category);
    }
}