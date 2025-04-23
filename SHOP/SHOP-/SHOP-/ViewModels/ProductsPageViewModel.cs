using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.ViewModels.SubCategories;

namespace SHOP.ViewModels;

public partial class ProductsPageViewModel() : PageViewModel(ApplicationPageNames.Products)
{
    private readonly MainWindowViewModel _main;
    public string Category { get;}

    public ProductsPageViewModel(string category, MainWindowViewModel main) : this()
    {
        _main = main;
        Category = category;
    }
    
    [RelayCommand]
    public void GoBackHome()
    {
        _main.CurrentPage = new HomePageViewModel();  // this
    }
}