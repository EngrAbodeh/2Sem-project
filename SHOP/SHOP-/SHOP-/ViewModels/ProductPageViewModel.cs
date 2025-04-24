using System;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;

namespace SHOP.ViewModels;

public partial class ProductPageViewModel() : PageViewModel(ApplicationPageNames.Product)
{
    // shows one product! (item details)
    
    private readonly ProductsPageViewModel _products;

    public string Price { get; set; } = "1000 EURO";



}