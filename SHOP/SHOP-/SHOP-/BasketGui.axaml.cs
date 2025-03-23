using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.ViewModels;

namespace SHOP;

public partial class BasketGUI : Window
{
    public BasketGUI()
    {
        InitializeComponent();
        DataContext = new BasketViewModel();
    }
    
    
}

public class Product
{
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public partial class BasketViewModel : ObservableObject
{
    private bool _searchVisible;
    private ObservableCollection<Product> _basketItems;
    
    public ObservableCollection<Product> BasketItems
    {
        get => _basketItems;
        set => SetProperty(ref _basketItems, value);
    }
    
    public decimal TotalPrice => BasketItems.Sum(item => item.Price * item.Quantity);
    
    public bool SearchVisible
    {
        get => _searchVisible;
        set => SetProperty(ref _searchVisible, value);
    }
    
    public ICommand RemoveItemCommand { get; }
    public ICommand ClearBasketCommand { get; }
    public ICommand ToggleSearchVisibilityCommand { get; }
    public ICommand BasketButtonRedirectCommand { get; }
    
    public BasketViewModel()
    {
        BasketItems = new ObservableCollection<Product>
        {
            new Product { ProductName = "Mouse", Price = 1000.00m, Quantity = 10 },
            new Product { ProductName = "Headphone", Price = 1500.00m, Quantity = 4 },
        };
        
        RemoveItemCommand = new RelayCommand<Product>(RemoveItem);
        ClearBasketCommand = new RelayCommand(ClearBasket);
        ToggleSearchVisibilityCommand = new RelayCommand(ToggleSearchVisibility);
        BasketButtonRedirectCommand = new RelayCommand(BasketButtonRedirect);
    }
    
    private void RemoveItem(Product? item)
    {
        if (BasketItems.Contains(item))
        {
            BasketItems.Remove(item);
            OnPropertyChanged(nameof(TotalPrice));
        }
    }
    
    private void ClearBasket()
    {
        BasketItems.Clear();
        OnPropertyChanged(nameof(TotalPrice));
    }
    
    private void ToggleSearchVisibility()
    {
        SearchVisible = !SearchVisible;
       
    }
    
    private void BasketButtonRedirect()
    {
        var basketWindow = new BasketGUI();
        basketWindow.Show();
        
    }
}


