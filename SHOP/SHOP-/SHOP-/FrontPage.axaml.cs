using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace SHOP;

public partial class FrontPage : Window
{
    private bool _searchVisible = false;
   
    public FrontPage()
    {
        InitializeComponent();
    }

    private void BasketButtonRedirect(object? sender, RoutedEventArgs e)
    {
        // instantiating an object of the new (BasketGUI)
        var basketGui = new BasketGUI();
        basketGui.Show();
        this.Close();
    }

    private void ToggleSearchVisibility(object? sender, RoutedEventArgs e)
    {
        _searchVisible = !_searchVisible;
        this.FindControl<TextBox>("SearchTextBox").IsVisible = _searchVisible;
    }

    private void Laptops_OnClick(object? sender, RoutedEventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void Desktop_PC_OnClick(object? sender, RoutedEventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void Monitors_OnClick(object? sender, RoutedEventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void PC_COMP_OnClick(object? sender, RoutedEventArgs e)
    {
        throw new System.NotImplementedException();
    }
}