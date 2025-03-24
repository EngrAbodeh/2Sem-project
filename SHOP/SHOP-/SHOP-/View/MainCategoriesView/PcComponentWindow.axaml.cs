using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SHOP.ViewModels.MainCategories;

namespace SHOP.View.MainCategoriesView;

public partial class PcComponentWindow : Window
{
    public PcComponentWindow()
    {
        InitializeComponent();
        DataContext = new PCComponentViewModel();
    }
}