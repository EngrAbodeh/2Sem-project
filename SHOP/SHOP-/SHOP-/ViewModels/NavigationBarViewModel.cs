using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;
using SHOP.Factories;
using SHOP.ViewModels.SubCategories;

namespace SHOP.ViewModels;

public partial class NavigationBarViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage;
    
    private readonly MainWindowViewModel _main;
    private PageFactory _pageFactory;

    public NavigationBarViewModel(MainWindowViewModel main)
    {
        _main = main;
    }

    public NavigationBarViewModel()
    {
        CurrentPage = new HomePageViewModel(); //this 
    }

    
    [RelayCommand]
    private void GoHome() => CurrentPage = _pageFactory.GetPageViewModel(ApplicationPageNames.Home);
}