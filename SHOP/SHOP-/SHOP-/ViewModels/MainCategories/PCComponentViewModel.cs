using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SHOP.ViewModels.MainCategories;

public partial class PCComponentViewModel : ObservableObject
{
    [ObservableProperty]
    private bool searchVisible;
    
    public IRelayCommand ToggleSearchVisibilityCommand { get; }

    public PCComponentViewModel()
    {
        ToggleSearchVisibilityCommand = new RelayCommand(ToggleSearchVisibility);
    }
    
    private void ToggleSearchVisibility() => SearchVisible = !SearchVisible;
    
    
    // command for Graphics card
    // command for Processors
    // command for RAM
    // command for Motherboard
    // command for Cases
    // command for Accessories
}