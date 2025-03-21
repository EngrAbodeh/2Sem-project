using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Tmds.DBus.Protocol;

namespace SHOP;

public partial class CustomDialog : Window
{
    public CustomDialog(string message)
    {
         InitializeComponent();
        this.FindControl<TextBlock>("MessageText").Text = message;
    }
    
    private void CloseDialog(object sender, RoutedEventArgs e)
    {
        this.Close();
    }
}