using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Factories;

namespace SHOP.ViewModels;

public partial class HomePageViewModel() : PageViewModel(ApplicationPageNames.Home)
{
    private readonly MainWindowViewModel _main;
    
    public CategoryViewModel CategoryVm { get; }
    
    
    
    public HomePageViewModel(MainWindowViewModel main) : this() 
    {
        _main = main;
        
        CategoryVm = new CategoryViewModel(main); // todo: check where to run the Async function LoadCategories!
    }

   
    
}