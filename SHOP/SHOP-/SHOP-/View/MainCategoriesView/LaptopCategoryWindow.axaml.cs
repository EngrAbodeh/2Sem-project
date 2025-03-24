using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SHOP.ViewModels.MainCategories;

namespace SHOP.View;

public partial class LaptopCategoryWindow : Window
{
    public LaptopCategoryWindow()
    {
        InitializeComponent();
        DataContext = new LaptopViewModel(); 
    }
}