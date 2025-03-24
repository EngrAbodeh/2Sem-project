
using Avalonia.Controls;

using SHOP.ViewModels.MainCategories;


namespace SHOP.View;


public partial class DesktopPcCategoryWindow : Window
{
    public DesktopPcCategoryWindow()
    {
        InitializeComponent();
        DataContext = new DesktopPcViewModel();
    }
}