using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PIM.Data;
using SHOP.Data;
using SHOP.Interfaces;
using SHOP.Models;
using SHOP.Services;

namespace SHOP.ViewModels;

public partial class CartViewModel : PageViewModel
{
    public ICartService CartService { get; }
    
    [ObservableProperty] private ObservableCollection<ProductModel> _productslist;
    
    public CartViewModel() : base(ApplicationPageNames.Cart)
    {
        
    }

    public CartViewModel(MainWindowViewModel main, ICartService cartService) : this()
    {
        CartService = cartService;
    }

    [RelayCommand]
    public async Task LoadProductsAsync()
    {
        var productsList = await CartService.GetItemsList(); // Await the async method to get the list
        Productslist = new ObservableCollection<ProductModel>(productsList); // Convert List to ObservableCollection
        
       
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