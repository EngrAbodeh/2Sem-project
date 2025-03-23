using Avalonia.Controls;

using SHOP.ViewModels;

namespace SHOP;

public partial class BasketGUI : Window
{
    public BasketGUI()
    {
        InitializeComponent();
        DataContext = new BasketViewModel();
    }
}


