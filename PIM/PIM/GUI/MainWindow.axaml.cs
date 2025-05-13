using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Controls.Shapes;
using Avalonia.Threading;
using Npgsql;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Interactivity;
using PIM.Data;
using System.Xml;
using Path = System.IO.Path;

namespace PIM;

using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using PIM;
using System.IO;
using System.Linq;
using System.Text;
using Tmds.DBus.Protocol;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    ProductsAPI productsAPI;
    public MainWindow()
    {
        InitializeComponent();
        UserCredentials.credentials = new UserCredentials(UserCredentials.filePath); // Initialize credentials in constructor
        UserCredentials.ConnectionString =
            $"Host=localhost;Port=5432;Username={UserCredentials.username};Password={UserCredentials.credentials.GetPassword(UserCredentials.username)};Database=postgres";
        productsAPI = ProductsAPI.GetProductAPI();

        this.Opened += OnOpened;
    }

    public async void OnOpened(object? sender, EventArgs e)
    {
        DatabaseConnection? connection = new DatabaseConnection(UserCredentials.ConnectionString);
        await connection.StartAsync();
        productsAPI.SetConnection(connection);
    }
}


