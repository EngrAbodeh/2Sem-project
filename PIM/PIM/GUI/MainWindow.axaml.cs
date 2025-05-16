using System;
using System.ComponentModel;
using Avalonia.Controls;
using PIM.Data;

namespace PIM;
public partial class MainWindow : Window, INotifyPropertyChanged
{
    ProductsAPI productsAPI;
    public MainWindow()
    {
        UserCredentials.credentials = new UserCredentials(UserCredentials.filePath); // Initialize credentials in constructor
        UserCredentials.ConnectionString =
            $"Host=localhost;Port=5432;Username={UserCredentials.username};Password={UserCredentials.credentials.GetPassword(UserCredentials.username)};Database=postgres";
        productsAPI = ProductsAPI.GetProductAPI();
        productsAPI.SetConnection( new DatabaseConnection(UserCredentials.ConnectionString));
        InitializeComponent();
    }

    
    //Method to make all tabs visible when after log in
    public void ShowAllTabs()
    {
        UserManagementTab.IsVisible = true;
        //DeleteProductTab.IsVisible = true;
        //AddProductTab.IsVisible = true;
        //UpdateProductTab.IsVisible = true;
        //PictureIdentifierTab.IsVisible = true;
        ImportExportTab.IsVisible = true;
        ViewProductsTab.IsVisible = true;
    }
    //Method to make all tabs visible when after log in
    public void HideAllTabs()
    {
        UserManagementTab.IsVisible = false;
        //DeleteProductTab.IsVisible = false;
        //AddProductTab.IsVisible = false;
        //UpdateProductTab.IsVisible = false;
        //PictureIdentifierTab.IsVisible = false;
        ImportExportTab.IsVisible = false;
        ViewProductsTab.IsVisible = false;
    }


}


