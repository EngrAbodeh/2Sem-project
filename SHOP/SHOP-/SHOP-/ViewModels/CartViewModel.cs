using CommunityToolkit.Mvvm.ComponentModel;
using SHOP.Data;
using SHOP.Models;

namespace SHOP.ViewModels;

public partial class CartViewModel : PageViewModel
{
    private CartModel CartModel { get; set; }
    
    public CartViewModel() : base(ApplicationPageNames.Cart)
    {
    }

    public CartViewModel(MainWindowViewModel main) : this()
    {
        CartModel = new CartModel();
    }

    
    
    
}