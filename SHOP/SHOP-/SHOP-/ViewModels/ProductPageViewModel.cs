using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SHOP.Data;

namespace SHOP.ViewModels;

public partial class ProductPageViewModel() : PageViewModel(ApplicationPageNames.Product)
{
    // shows one product! (item details)
    
    private readonly ProductsPageViewModel _products;

    // properties of a product
    
    // add properties
/// <summary>
/// if the product properties are reused in other pages, we will have to use a dependent class.
/// it will work for now, since this is a simple small app. 
/// </summary>
    [ObservableProperty] private string name;
    [ObservableProperty] private string manufacturer;
    [ObservableProperty] private decimal retailPrice;
    [ObservableProperty] private decimal salesPrice;
    [ObservableProperty] private int height;
    [ObservableProperty] private int width;
    [ObservableProperty] private int depth;
    [ObservableProperty] private decimal weight;
    [ObservableProperty] private string color;
    [ObservableProperty] private string shortDescription;
    [ObservableProperty] private string longDescription;
    [ObservableProperty] private string? imageUrl;

    public string Dimensions => $"{height} x {width} x {depth} cm";

    // fetch product's pictures from DAM

    // fetch product's  description from PIM

    // fetch product's  specifications from PIM

    // fetch product's  



}