using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PIM.Data;
using SHOP.Data;
using SHOP.Interfaces;
using SHOP.Models;
using SHOP.Services;
using System.Collections.Generic;
//using OMS.DataTypes;



namespace SHOP.ViewModels;

public partial class CartViewModel : PageViewModel
{
    public ICartService CartService { get; }
    
    [ObservableProperty] private ObservableCollection<KeyValuePair<ProductModel, int>> _productslist;
    
    [ObservableProperty] private float totalPrice;

    public string EstimatedDelivery => $"Estimated Delivery: {DateTime.Now.AddDays(1):dd MMMM yyyy}";

    
    //[ObservableProperty]
    //private Customer customer;
    
    public CartViewModel() : base(ApplicationPageNames.Cart)
    {
        
    }

    public CartViewModel(MainWindowViewModel main, ICartService cartService) : this()
    {
        CartService = cartService;
        //customer = new Customer(CustomerType.Private, "Emilio",  "Jaijeh", "EmilioJaijeh@gmail.com", 1, new Address("Maniak street", 60821, "Muzambik", "Madrid"));

    }

    [RelayCommand]
    public async Task LoadProductsAsync()
    {
        var productsList = await CartService.GetItemsList(); // Await the async method to get the list
        Productslist = new ObservableCollection<KeyValuePair<ProductModel, int>>((IEnumerable<KeyValuePair<ProductModel, int>>)productsList); // Convert List to ObservableCollection
        var total = await CartService.getTotal();
        TotalPrice = total;
    }
    
    /*
     * [RelayCommand]
    public void RemoveItem(int sku)
    {
        _cartService.RemoveItem(sku);
    }
     * 
     */
    
    
}