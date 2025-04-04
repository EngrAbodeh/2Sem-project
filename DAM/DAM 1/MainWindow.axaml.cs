// Importing necessary system libraries

using System;
using System.Collections.Generic; // Allows us to work with lists and collections.
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls; // Gives us access to user interface (UI) components such as buttons, text boxes, and lists.
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Npgsql; // Allows us to work with the database

namespace Search_and_Replace;

public partial class MainWindow : Window
{
    // The connection to the database
    private readonly string connString = "Host=localhost; Port=5432; Database=2nd_sem-2-DAM; Username=2nd_sem_user; Password=Password";

    // A list of words that will be used for searching
    private List<string> items = new List<string> // must be made to get Product_Id, Tags, Productname and print the result.
        {
        "Desktop",
        "Mouse",
        "Keyboard",
        "Laptop",
        "Gaming",
        "School",
        "Monitor",
        "Component",
        "Graphics card",
        "Processor",
        "RAM",
        "Motherboard",
        "Cases",
        "White",
        "Black"
        };

    // Constructor: This function is called when the application starts.
    public MainWindow()
    {
        InitializeComponent(); // This sets up the user interface (UI) using the XAML file.
        LoadFiles();

        // Populating the list box with initial items
        ResultsList.ItemsSource = items;
    }

    // This function is triggered when the search button is clicked.
    private void OnSearchClicked(object? sender, RoutedEventArgs e)
    {
        // Getting the text the user entered in the search box.
        // The ?. ensures that if the search box is empty, it won't cause an error.
        // Trim() removes any extra spaces before or after the text.
        // ToLower() converts everything to lowercase so the search is not case-sensitive.
        // ?? "" makes sure that if the search box is empty or null, it becomes an empty string ("").
        string query = SearchBox.Text?.Trim().ToLower() ?? "";

        // If the user didn't enter anything in the search box:
        if (string.IsNullOrWhiteSpace(query))
        {
            // Show all the original items in the list box.
            ResultsList.ItemsSource = items;
        }
        else
        {
            // Filter the items and only keep those that contain the search text.
            // The Where() function checks each item in the list.
            // The i.ToLower().Contains(query) part ensures that the search is case-insensitive.
            ResultsList.ItemsSource = items.Where(i => i.ToLower().Contains(query)).ToList();
        }
    }



    // This function is triggered when the "Open File" button is clicked.
    private async void OpenFile(object? sender, RoutedEventArgs e)
    {
        // Get the top-level window to display the file picker dialog.
        var topLevel = TopLevel.GetTopLevel(this);

        // Open the file picker dialog for the user to choose a file.
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open Text File", // The title of the dialog window.
            AllowMultiple = false // The user can only select one file at a time.
        });

        // If at least one file was selected:
        if (files.Count >= 1)
        {
            // Open the first selected file for reading.
            await using var stream = await files[0].OpenReadAsync();
            using var streamReader = new StreamReader(stream);

            // Read the content of the file into a string.
            var fileContent = await streamReader.ReadToEndAsync();

            // Display the file content in the text box.
            if (ContentBox != null)
            {
                ContentBox.Text = fileContent;
            }
        }
    }

    // This function is triggered when the "Save File" button is clicked.
    private async void SaveFile(object? sender, RoutedEventArgs e)
    {
        // Get the top-level window to display the save file dialog.
        var topLevel = this.VisualRoot as TopLevel;

        // Open the save file dialog for the user to choose a location.
        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Text File" // The title of the dialog window.
        });

        if (file is not null)
        {
            // Open writing stream from the file.
            await using var stream = await file.OpenWriteAsync();
            using var streamWriter = new StreamWriter(stream);
            // Write some content to the file.
            await streamWriter.WriteLineAsync(ContentBox.Text);
        }
    }

    // for the Tags
    private void LoadFiles()
    {
        var fileDropdown = this.FindControl<ComboBox>("FileDropdown");
        var products = new List<ProductItem>();

        using (var conn = new NpgsqlConnection(connString))
        {
            conn.Open();
            string query = "SELECT id, filename FROM products;";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new ProductItem
                {
                    Id = reader.GetInt32(0),
                    Filename = reader.GetString(1)
                });
            }
        }

        fileDropdown.ItemsSource = products;
    }

    private void SaveTags(object? sender, RoutedEventArgs e)
    {
        var fileDropdown = this.FindControl<ComboBox>("FileDropdown");
        var tagInput = this.FindControl<TextBox>("TagInput");

        if (fileDropdown.SelectedItem is ProductItem selectedProduct && !string.IsNullOrWhiteSpace(tagInput.Text))
        {
            string[] tags = tagInput.Text.Split(',', StringSplitOptions.TrimEntries);
            AddTagsToMedia(selectedProduct.Filename, tags);
        }

    }

    private void AddTagsToMedia(string filename, string[] newTags)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        Console.WriteLine($"Adding tags for file: {filename}");
        Console.WriteLine($"Tags: {string.Join(", ", newTags)}");

        // Get the product ID
        int? productId = null;
        string getProductIdQuery = "SELECT id FROM products WHERE filename = @filename;";
        using (var getProductCmd = new NpgsqlCommand(getProductIdQuery, conn))
        {
            getProductCmd.Parameters.AddWithValue("@filename", filename);
            productId = getProductCmd.ExecuteScalar() as int?;

            if (productId == null)
            {
                Console.WriteLine($"Error: No product found with filename '{filename}'");
                return;
            }
        }

        foreach (var tag in newTags)
        {
            int tagId;

            // Check if tag already exists
            string checkTagQuery = "SELECT id FROM tags WHERE tagname = @tagname;";
            using (var checkTagCmd = new NpgsqlCommand(checkTagQuery, conn))
            {
                checkTagCmd.Parameters.AddWithValue("@tagname", tag);
                var result = checkTagCmd.ExecuteScalar();

                if (result == null)
                {
                    // Tag does not exist, insert it
                    string insertTagQuery = "INSERT INTO tags (tagname) VALUES (@tagname) RETURNING id;";
                    using var insertTagCmd = new NpgsqlCommand(insertTagQuery, conn);
                    insertTagCmd.Parameters.AddWithValue("@tagname", tag);
                    tagId = (int)insertTagCmd.ExecuteScalar();
                }
                else
                {
                    tagId = (int)result;
                }
            }

            // Now insert into productTag (if not exists)
            string insertProductTagQuery = @"
            INSERT INTO productTag (product_id, tag_id)
            VALUES (@productId, @tagId)
            ON CONFLICT DO NOTHING;";

            using (var insertProductTagCmd = new NpgsqlCommand(insertProductTagQuery, conn))
            {
                insertProductTagCmd.Parameters.AddWithValue("@productId", productId);
                insertProductTagCmd.Parameters.AddWithValue("@tagId", tagId);
                insertProductTagCmd.ExecuteNonQuery();
            }
        }

        Console.WriteLine("Tags successfully linked to the product.");
    }

    // Helping with the filename dropdown
    public class ProductItem
    {
        public int Id { get; set; }
        public string Filename { get; set; }

        public override string ToString() => Filename; 
    }

}