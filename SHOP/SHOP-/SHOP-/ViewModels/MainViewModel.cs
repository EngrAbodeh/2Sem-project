using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.ViewModels.MainCategories;

namespace SHOP.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] 
    private ViewModelBase _currentPage;

    private readonly DesktopPcViewModel _desktopPcPage = new();
    private readonly LaptopViewModel _laptopPage = new();
    private readonly MonitorViewModel _monitorPage = new();
    private readonly PCComponentViewModel _pcComponentPage = new();
    private readonly FrontPageViewModel _frontPage = new();


    public MainViewModel()
    {
        CurrentPage = _frontPage;
    }
   
    [RelayCommand]
    private void GoToDesktopPage() => CurrentPage = _desktopPcPage;
    
    [RelayCommand]
    private void GoToLaptopPage() => CurrentPage = _laptopPage;
    
    [RelayCommand]
    private void GoToMonitorPage() => CurrentPage = _monitorPage;
    
    [RelayCommand]
    private void GoToPcCompPage() => CurrentPage = _pcComponentPage;
    
    [RelayCommand]
    private void GoBackToFrontPage() => CurrentPage = _frontPage;
    
}