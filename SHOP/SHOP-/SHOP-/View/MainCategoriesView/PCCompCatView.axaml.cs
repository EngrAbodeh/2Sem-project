using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SHOP.View.MainCategoriesView;

public partial class PCCompCatView : UserControl
{
    public PCCompCatView()
    {
        InitializeComponent();
        DataContext = new PCCompCatView();
    }
}