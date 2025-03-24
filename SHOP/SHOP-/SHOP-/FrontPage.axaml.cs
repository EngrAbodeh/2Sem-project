using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using SHOP.ViewModels;

namespace SHOP;

public partial class FrontPage : Window
{
    private bool _searchVisible = false;
    public FrontPage()
    {
        InitializeComponent();
        DataContext = new FrontPageViewModel();
    }
}