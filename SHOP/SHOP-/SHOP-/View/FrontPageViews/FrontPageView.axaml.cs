using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
namespace SHOP;

public partial class FrontPageView : Window
{
    private bool _searchVisible = false;
    public FrontPageView() 
    {
        InitializeComponent();
    }

    // Basket Button logic: (implement)
   
    
    // Toggle Search Button logic
    private void ToggleSearchVisibility(object? sender, RoutedEventArgs e)
    {
        _searchVisible = !_searchVisible;
        this.FindControl<TextBox>("SearchTextBox").IsVisible = _searchVisible;
    }

    
    
   
}
