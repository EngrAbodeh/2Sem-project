using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using PIM.Data;
using PIM.Data.Queries;
using PIM.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace PIM;

public partial class ViewAllProducts : UserControl
{
    ProductsAPI productsAPI;
    ObservableCollection<ProductInternalDisplay> displayedProducts = new(); // The collection that holds all products to be shown
    ItemsControl productsItemControl; // The actual AXAML obejct

    HashSet<ProductInternalDisplay> selectedProducts = new();

    public ViewAllProducts()
    {
        InitializeComponent();
        productsAPI = ProductsAPI.GetProductAPI();

        productsItemControl = this.FindControl<ItemsControl>("ProductsItemControl");
        productsItemControl.ItemsSource = displayedProducts; // Bind product collection to XAML
    }

    private async void SearchButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        displayedProducts.Clear();
        string? searchTerm = SearchBar.Text;

        List<ProductDisplay> products = await productsAPI.FindProducts(null, searchTerm, null, null); // Fetch products        
        RefillCollection(products);
    }

    private void RefillCollection(List<ProductDisplay> list)
    {
        foreach (ProductDisplay p in list)
        {
            displayedProducts.Add( (ProductInternalDisplay) p);
        }

    }

    private async void DeleteSelected(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

        List<DeleteSingleQuery> queries = new();

        foreach(ProductInternalDisplay product in selectedProducts)
        {
            Dictionary<string, object?> param = new Dictionary<string, object?>();
            param.Add("@id", product.Sku);
            queries.Add(new DeleteSingleQuery(param));

        }
       
        DatabaseConnection connection = productsAPI.GetConnection();
        bool querySucces = await connection.ExecuteQueriesAsync(queries);

        if (!querySucces)
        {
            return;
        }

        foreach(ProductInternalDisplay product in selectedProducts)
        {
            displayedProducts.Remove(product);
        }
        selectedProducts.Clear();
        return;
    }

    private void CheckboxClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        CheckBox checkbox = (CheckBox)sender!;
        ProductInternalDisplay product = (ProductInternalDisplay)(checkbox).DataContext!;
        bool? isChecked = checkbox.IsChecked;

        if (isChecked == null)
        {
            return;
        } 
        else if (isChecked == true)
        {
            selectedProducts.Add(product);
        } else
        {
            selectedProducts.Remove(product);
        }
    }
}