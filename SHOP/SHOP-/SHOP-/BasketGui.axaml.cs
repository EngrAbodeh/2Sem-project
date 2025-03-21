using System.ComponentModel;
using Tmds.DBus.Protocol;

namespace SHOP;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using System.Collections.ObjectModel;
using System.Linq; // for LINQ method (Sum-method)
using System.Windows.Input;
using System;


public class Product
{
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public partial class BasketGUI : Window,  INotifyPropertyChanged
{
    private bool _searchVisible = false;
    
    public decimal TotalPrice => BasketItems.Sum(item => item.Price * item.Quantity); // total price with getter
    
    public ICommand CheckoutCommand { get; }
    public ICommand RemoveItemCommand { get; }
    public ICommand ClearBasketCommand { get; }
    
    public event PropertyChangedEventHandler? PropertyChanged;
   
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
        RemoveItemCommand = new RelayCommand<Product>(item=>RemoveItem(item));  // requires a generic class.
        ClearBasketCommand = new RelayCommand<object>(_=>ClearBasket());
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

   /* private void RemoveItem(object? sender, RoutedEventArgs e)
    {
        //  button logic implementation
    }
*/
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
            var dialog = new CustomDialog("Your Basket is empty!");
            dialog.ShowDialog(this);
            return;
        }
        
        var basketWindow = new BasketGUI();
        basketWindow.Show();
        this.Close();
    }
    

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    private ObservableCollection<Product> _basketItems = new ObservableCollection<Product>(); // the right-side ensures BasketItems is never null.
    public ObservableCollection<Product> BasketItems
    {
        get => _basketItems;
        set
        {
            _basketItems = value;
            OnPropertyChanged(nameof(BasketItems));
            OnPropertyChanged(nameof(TotalPrice)); //ensure UI updates TotalPrice when BasketItems changes.
        }
    }
    private void RemoveItem(object? parameter)
    {
        if (parameter is Product item)
        {
            if (BasketItems.Contains(item))
            {
                BasketItems.Remove(item);
               
                OnPropertyChanged(nameof(TotalPrice)); // updates the UI (TotalPrice) , when an item is removed    
            }
                
        }
        
    }

    private void ClearBasket()
    {
        BasketItems.Clear();
        OnPropertyChanged(nameof(TotalPrice)); // Ensures UI update TotalPrice whn basket is cleared.
    }
}

// for using the MVVM (Model-View-ViewModel) for handling command logic --- Helpful when doing Unit-Testing
public class RelayCommand<T> : ICommand
{
    
    private readonly Action<object?> _execute;
    private readonly Predicate<object?>? _canExecute; 
    public event EventHandler? CanExecuteChanged;
    
    // constructor:

    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute?? throw new ArgumentException(nameof(execute));
        _canExecute = canExecute;
    }
    
    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    
    // Execute Method:
    
    public void Execute(object? parameter) => _execute(parameter); // execures the command by invoking the _execute action with provided parameter.
    
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

}

public class MyViewModel
{
    public RelayCommand<object> MyCommand { get; }
    public ICommand MyCommand2 { get; }

    public MyViewModel()
    {
        MyCommand = new RelayCommand<object>(ExecuteCommand, CanExecuteCommand);
    }

    private void ExecuteCommand(object? parameter)
    {
        Console.WriteLine("The command is executed");
    }

    private bool CanExecuteCommand(object? parameter)
    {
        return true;
    }
}