using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SHOP;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
public partial class BasketGUI : Window
{
    private bool _searchVisible = false;
    public BasketGUI()
    {
        InitializeComponent();
    }


    private void CheckOutButtonClick(object? sender, RoutedEventArgs e)
    {
        var basketview = new BasketGUI();
    }

    private void ToggleSearchVisibility(object? sender, RoutedEventArgs e)
    {
        _searchVisible = !_searchVisible;
        this.FindControl<TextBox>("SearchTextBox").IsVisible = _searchVisible;
    }

    private void BasketButtonRedirect(object? sender, RoutedEventArgs e)
    {
        // creating an instance of the new window (BasketGUI)
        var basketWindow = new BasketGUI();
        basketWindow.Show();
        this.Close();
        
    }
}