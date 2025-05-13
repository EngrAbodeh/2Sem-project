using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using PIM.Data;
using PIM.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace PIM;

public partial class ViewAllProducts : UserControl
{
    ProductsAPI productsAPI;
    ObservableCollection<ProductInternalDisplay> displayedProducts = new(); // The collection that holds all products to be shown
    ItemsControl productsItemControl; // The actual AXAML obejct
    public ViewAllProducts()
    {
        InitializeComponent();
        productsAPI = ProductsAPI.GetProductAPI();

        productsItemControl = this.FindControl<ItemsControl>("ProductsItemControl");
        productsItemControl.ItemsSource = displayedProducts; // Bind product collection to XAML
    }

    private async void SearchButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string? searchTerm = SearchBar.Text;

        List<ProductDisplay> products = await productsAPI.FindProducts(null, searchTerm, null, null); // Fetch products        
        RefillCollection(products);
    }

    private void RefillCollection(List<ProductDisplay> list)
    {
        displayedProducts.Clear();

        foreach (ProductDisplay p in list)
        {
            displayedProducts.Add( (ProductInternalDisplay) p);
        }

    }
}