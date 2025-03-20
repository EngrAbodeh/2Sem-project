using Tmds.DBus.Protocol;

namespace SHOP;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using System.Collections.ObjectModel;
using System.Linq; // for LINQ method (Sum-method)
using System.Windows.Input;

public class Product
{
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public partial class BasketGUI : Window
{
    private bool _searchVisible = false;
    public ObservableCollection<Product> BasketItems { get; set; } // dec. basketItem and TotalPrice
    public decimal TotalPrice => BasketItems.Sum(item => item.Price * item.Quantity); // total price with getter
    public ICommand CheckoutCommand { get; }
    public ICommand RemoveItemCommand { get; }
    public ICommand ClearBasketCommand { get; }
   
    public BasketGUI()
    {
        InitializeComponent();
        DataContext = this;  // Set DataContext so XAML bindings work
        
        // sample items only for demonstrating. Should be removed when connected to data.
        BasketItems = new ObservableCollection<Product>
        {
            new Product { ProductName = "Mouse", Price = 1000.00m, Quantity = 10 },
            new Product { ProductName = "Headphone", Price = 1500.00m, Quantity = 4 },
        };
        
        // commands:
        RemoveItemCommand = new RelayCommand<Product>(RemoveItem);
        ClearBasketCommand = new RelayCommand(ClearBasket);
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

    private void RemoveItem(object? sender, RoutedEventArgs e)
    {
        //  button logic implementation
    }

    private void ContinueShopping(object? sender, RoutedEventArgs e)
    {
        // logic implementation
        var ProductPage = new MainPage();
        ProductPage.Show();
    }

    private void Checkout(object? sender, RoutedEventArgs e)
    {
        // logic implementation
        if (BasketItems.Count == 0)
        {
            MessageBox.Show("Your Basket is empty!");
            return;
        }
        
        var basketWindow = new BasketGUI();
        basketWindow.Show();
        this.Close();
    }

    private void RemoveItem(Product item)
    {
        BasketItems.Remove(item);
        OnPropertyChanged(nameof(TotalPrice)); // updates the total price
    }

    private void ClearBasket()
    {
        BasketItems.Clear();
        OnPropertyChanged(nameof(TotalPrice));
    }
}