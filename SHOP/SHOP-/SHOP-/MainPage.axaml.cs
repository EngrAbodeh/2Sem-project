using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
namespace SHOP;

public partial class MainPage : Window
{
    private bool _searchVisible = false;
    public MainPage() 
    {
        InitializeComponent();
    }

    // Basket Button logic
    private void BasketButtonRedirect(object? sender, RoutedEventArgs routedEventArgs)
    {
        // creating an instance of the new window (BasketGUI)
        var basketWindow = new BasketGUI();
        basketWindow.Show();
        this.Close();
    }
    
    // Toggle Search Button logic
    private void ToggleSearchVisibility(object? sender, RoutedEventArgs e)
    {
        _searchVisible = !_searchVisible;
        this.FindControl<TextBox>("SearchTextBox").IsVisible = _searchVisible;
    }

    
    
   
}
