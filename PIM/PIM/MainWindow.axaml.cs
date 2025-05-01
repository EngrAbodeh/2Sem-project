using Avalonia.Controls;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Interactivity;

namespace PIM;
using PIM;  


public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MyComboBox.ItemsSource = _availableTags;
    }
    private const string ConnectionString = "Host=localhost;Port=5432;Username=postgres;Password=Post123;Database=postgres";

    public static async Task<NpgsqlConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    // Evt lave en exception handling til tomme felter i Add product.
    // være sikker på at tags kan blive omdannet til SQL.
    
    public static async Task InsertProductAsync(string name, string manufacturer, float retail_price, float sales_price_vat, float height, float width, float depth, float weight, string color, string long_d, string category)
    {
                using var connection = await GetConnectionAsync();
                using var command = new NpgsqlCommand("INSERT INTO products (name, manufacturer, retail_price, sales_price_vat, height, width, depth, weight, color, long_descr, category) VALUES (@nam, @manu, @ret_price, @sale_price_var, @hei, @wid, @dep, @wei, @col, @long_d, @cat)", connection);
                command.Parameters.AddWithValue("@nam", name);
                command.Parameters.AddWithValue("@manu", manufacturer);
                command.Parameters.AddWithValue("@ret_price", retail_price);
                command.Parameters.AddWithValue("@sale_price_var", sales_price_vat);
                command.Parameters.AddWithValue("@hei", height);
                command.Parameters.AddWithValue("@wid", width);
                command.Parameters.AddWithValue("@dep", depth);
                command.Parameters.AddWithValue("@wei", weight);
                command.Parameters.AddWithValue("@col", color);
                command.Parameters.AddWithValue("@long_d", long_d);
                command.Parameters.AddWithValue("@cat", category);
                await command.ExecuteNonQueryAsync();
    }
    
    public async void Add_Product(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string insert_name = P_name.Text;
        string inser_manu = P_manu.Text;
        float insert_retail_price = float.Parse(P_retprice.Text);
        float insert_sales_price_var = float.Parse(P_saleprice_vat.Text);
        float insert_hei = float.Parse(P_height.Text);
        float insert_wid = float.Parse((P_width.Text));
        float insert_dep = float.Parse(P_depth.Text);
        float insert_wei = float.Parse(P_weight.Text);
        string insert_col = P_color.Text;
        string insert_long_d = P_long_d.Text;
        string insert_cat = SelectedBox.Text;
        await InsertProductAsync(insert_name, inser_manu, insert_retail_price, insert_sales_price_var, insert_hei, insert_wid, insert_dep, insert_wei, insert_col, insert_long_d, insert_cat);
        Results.Text = $"Inserted product: {insert_name}";
    }


    private void ClearHandler(object? sender, RoutedEventArgs e)
    {
        P_name.Text = "";
        P_manu.Text = "";
        P_retprice.Text = "";
        P_saleprice_vat.Text = "";
        P_height.Text = "";
        P_width.Text = "";
        P_depth.Text = "";
        P_weight.Text = "";
        P_color.Text = "";
        P_long_d.Text = "";
    }
    
    private List<string> _availableTags = new()
    {
        "Tag 1", "Tag 2", "Tag 3"
    };
    
    private void MyComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (SelectedBox != null)
        {
            // Split existing values into a list
            var currentValues = string.IsNullOrEmpty(SelectedBox.Text)
                ? new List<string>()
                : SelectedBox.Text
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

            // Get the selected tag from the ComboBox
            if (MyComboBox.SelectedItem is string selected && !currentValues.Contains(selected))
            {
                currentValues.Add(selected);
                SelectedBox.Text = string.Join(", ", currentValues);

                AddTagToAvailableTags(selected);
            }
        }
        else
        {
            Console.WriteLine("SelectedBox is null");
        }

    }

    private void ClearTags_Click(object? sender, RoutedEventArgs e)
    {
        SelectedBox.Text = "";
    }

    private void NewCategory(object? sender, RoutedEventArgs e)
    {
        string newTag = NewTagTextBox.Text;

        if (!string.IsNullOrEmpty(newTag) && !_availableTags.Contains(newTag))
        {
            _availableTags.Add(newTag); 
            // Clear the existing binding
            MyComboBox.ItemsSource = null;
            MyComboBox.ItemsSource = _availableTags; // Rebind the updated list
        }
        NewTagConfirm.Text = $"Created tag: {newTag}";
    }

    private void AddTagToAvailableTags(string newTag)
    {
        // Add the new tag to _availableTags if it's not already present
        if (!_availableTags.Contains(newTag))
        {
            _availableTags.Add(newTag);

            // Rebind the ComboBox to the updated _availableTags list
            MyComboBox.ItemsSource = null; // Clear existing binding
            MyComboBox.ItemsSource = _availableTags; // Rebind the updated list
        }
    }
}