using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace SHOP.ViewModels.MainCategories;

public partial class DesktopPcViewModel : ObservableObject
{
    [ObservableProperty]
    private bool searchVisible;
    
    public IRelayCommand ToggleSearchVisibilityCommand { get; }
    
    
    public DesktopPcViewModel()
    {
        ToggleSearchVisibilityCommand = new RelayCommand(ToggleSearchVisibility);
    }
    
    private void ToggleSearchVisibility() => SearchVisible = !SearchVisible;
}