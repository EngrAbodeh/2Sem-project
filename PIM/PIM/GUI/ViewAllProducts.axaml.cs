using Avalonia.Controls;
using PIM.Data;
using PIM.Data.Queries;
using PIM.Models;
using PIM.Process.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace PIM;

public partial class ViewAllProducts : UserControl
{
    ProductsAPI productsAPI;
    ObservableCollection<ProductInternalDisplay> displayedProducts = new(); // The collection that holds all products to be shown
    ItemsControl productsItemControl; // The actual AXAML obejct

    HashSet<ProductInternalDisplay> selectedProducts = new();

    bool manualSelectionDisabled = false;
    public ViewAllProducts()
    {
        InitializeComponent();
        productsAPI = ProductsAPI.GetProductAPI();
        InitializeWindow();
    }

    private async void InitializeWindow()
    {
        manualSelectionDisabled = true;
        productsItemControl = this.FindControl<ItemsControl>("ProductsItemControl");
        productsItemControl.ItemsSource = displayedProducts; // Bind product collection to XAML

        List<Category> categories = Category.FromDictionary(await productsAPI.GetCategories());
        categories.Insert(0, new Category(-1, "None"));
        CategoryCombo.ItemsSource = categories;
        CategoryCombo.SelectedIndex = 0;

        List<string> sortByOptions = new List<string>()
        {
            "Sku",
            "Name",
            "Price",
        };
        SortCombo.ItemsSource = sortByOptions;
        SortCombo.SelectedIndex = 0;

        SortOrderCombo.ItemsSource = new List<string>()
        {
            "Ascending",
            "Descending"
        };
        SortOrderCombo.SelectedIndex = 0;
        manualSelectionDisabled = false;
        SearchButtonClick(null, null);
    }
    private void SearchOptionsChanged(object? sender, Avalonia.Controls.SelectionChangedEventArgs e) 
    {
        if (manualSelectionDisabled)
        {
            return;
        }
        SearchButtonClick(sender, e);
    }

    private async void SearchButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        displayedProducts.Clear();
        string? selectedCategory = CategoryCombo.SelectedItem.ToString();
        string? filterTerm = selectedCategory == "None" ? null : selectedCategory; // if  selectedItem is "None" then filterTerm = null
        
        string? searchTerm = SearchBar.Text;

        string? sortTerm = SortCombo.SelectedItem.ToString().ToLower();
        string? sortBy = SortOrderCombo.SelectedItem.ToString() == "Ascending" ? "ASC" : "DESC";
        List<ProductDisplay> products = await productsAPI.FindProducts(filterTerm, searchTerm, sortTerm, sortBy); // Fetch products        
        RefillCollection(products);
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
    private void RefillCollection(List<ProductDisplay> list)
    {
        foreach (ProductDisplay p in list)
        {
            displayedProducts.Add( (ProductInternalDisplay) p);
        }

    }

    private void EditClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ProductInternalDisplay product = (ProductInternalDisplay)((Button)sender!).DataContext!; // Casting to get actual product
        ProductsContent.Content = new UpdateProductView(product.Sku);
    }
}