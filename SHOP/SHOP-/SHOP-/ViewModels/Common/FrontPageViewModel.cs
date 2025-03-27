using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using SHOP.View;
using SHOP.View.MainCategoriesView;

namespace SHOP.ViewModels;

public partial class FrontPageViewModel : ObservableObject
{
    [ObservableProperty]
    private bool searchVisible;

    // property for the search button command: 
    public IRelayCommand ToggleSearchVisibilityCommand { get; }
    
    public IRelayCommand BasketButtonRedirectCommand { get; }
    
    public IRelayCommand DesktopPcCategoryRedirectCommand { get; }
    public IRelayCommand LaptopCategoryRedirectCommand { get; }
    public IRelayCommand MonitorCategoryRedirectCommand { get; }
    public IRelayCommand PcComponentRedirectCommand { get; }

    [ObservableProperty] 
    private object currentView; //  holds the currently displayed UserControl


    public FrontPageViewModel()
    {
        // command for Basket-button:
        ToggleSearchVisibilityCommand = new RelayCommand(ToggleSearchVisibility);
        
        // command for Search-button:
        BasketButtonRedirectCommand = new RelayCommand(BasketButtonRedirect);
        
        //commands for the Main-Categories (laptops - Desktop_PC - Monitors - PC_Comp.):
        DesktopPcCategoryRedirectCommand = new RelayCommand(DesktopPcCategoryRedirect);
        LaptopCategoryRedirectCommand = new RelayCommand(LaptopCategoryRedirect);
        MonitorCategoryRedirectCommand = new RelayCommand(MonitorCategoryRedirect);
        PcComponentRedirectCommand = new RelayCommand(PcComponentRedirect);
    }

    // methods of the commands:
    
    // Search Button method:
    private void ToggleSearchVisibility() => SearchVisible = !SearchVisible;
    
    // Basket Button method:
    private void BasketButtonRedirect()
    {
        var basketWindow = new BasketGUI();
        basketWindow.Show();
        
    }

    private void DesktopPcCategoryRedirect()
    {
       // var desktopPcCategoryWindow = new ;
        // desktopPcCategoryWindow.Show();
    }

    private void LaptopCategoryRedirect()
    {
        var laptopCategoryWindow = new LaptopCatView();
        //laptopCategoryWindow.Show();
    }

    private void MonitorCategoryRedirect()
    {
        var monitorCategoryWindow = new MonitorCatView();
       // monitorCategoryWindow.Show();
    }

    private void PcComponentRedirect()
    {
       // var pcComponentWindow = new PcComponentWindow();
       // pcComponentWindow.Show();
    }
}