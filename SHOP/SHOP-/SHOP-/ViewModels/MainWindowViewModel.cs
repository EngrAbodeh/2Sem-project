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

    [RelayCommand]
    public void NavigateToProducts(string category)
    {
        CurrentPage =_pageFactory.GetPageViewModel(ApplicationPageNames.Products);
    }
    
    public void NavigateToProduct()
    {
        CurrentPage = new ProductPageViewModel();
    }

    public MainWindowViewModel(PageFactory pageFactory)
    {
        _pageFactory= pageFactory;
        CurrentPage = new HomePageViewModel(this);
    }
    
    [RelayCommand]
    private void GoToHome() => CurrentPage =_pageFactory.GetPageViewModel(ApplicationPageNames.Home);
}