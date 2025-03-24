using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SHOP.ViewModels.MainCategories;

namespace SHOP.View;

public partial class MonitorCategoryWindow : Window
{
    public MonitorCategoryWindow()
    {
        InitializeComponent();
        DataContext = new MonitorViewModel();
    }
}