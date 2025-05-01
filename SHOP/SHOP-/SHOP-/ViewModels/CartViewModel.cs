using CommunityToolkit.Mvvm.ComponentModel;
using SHOP.Data;
using SHOP.Models;
using SHOP.Services;

namespace SHOP.ViewModels;

public partial class CartViewModel : PageViewModel
{
    private CartService CartService { get; set; }
    
    public CartViewModel() : base(ApplicationPageNames.Cart)
    {
        
    }

    public CartViewModel(MainWindowViewModel main) : this()
    {
        CartService = new CartService();
    }

    
    
    
}