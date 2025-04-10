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
        LoadFiles();//  Commented this out since I had problem with database. This needs to be fixed.

        // Populating the list box with initial items
        ResultsList.ItemsSource = items;
    }

    // This function is triggered when the search button is clicked.
    // This function is triggered when the search button is clicked.
    private void OnSearchClicked(object? sender, RoutedEventArgs e)
    {
        // Get the user input from the search box.
        string query = SearchBox.Text?.Trim() ?? "";

        // If the input is empty, show the original hardcoded items.
        if (string.IsNullOrWhiteSpace(query))
        {
            ResultsList.ItemsSource = items;
            return;
        }

        // Check if the input is a number. If it is, treat it as a product ID.
        if (int.TryParse(query, out int productId))
        {
            try
            {
                using var conn = new NpgsqlConnection(connString);
                conn.Open();

                // SQL query to get product details and tags by product ID
                string sql = @"
                SELECT p.id, p.filename, string_agg(t.tagname, ', ') AS tags
                FROM products p
                LEFT JOIN productTag pt ON p.id = pt.product_id
                LEFT JOIN tags t ON pt.tag_id = t.id
                WHERE p.id = @id
                GROUP BY p.id, p.filename;";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", productId);

                using var reader = cmd.ExecuteReader();
                var results = new List<string>();

                // Read the result and format the output string
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string filename = reader.GetString(1);
                    string tags = reader.IsDBNull(2) ? "No tags" : reader.GetString(2);
                    results.Add($"ID: {id}, Filename: {filename}, Tags: {tags}");
                }

                // If nothing was found, show a message
                if (results.Count == 0)
                {
                    results.Add("No product found with that ID.");
                }

                // Show the result in the list box
                ResultsList.ItemsSource = results;
            }
            catch (Exception ex)
            {
                ResultsList.ItemsSource = new List<string> { $"Error connecting to DB: {ex.Message}" };
            }
        }
        else
        {
            // If the input is not a number, use the original tag search in the hardcoded list
            ResultsList.ItemsSource = items.Where(i => i.ToLower().Contains(query.ToLower())).ToList();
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
        try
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
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Failed to load products: {ex.Message}");
        }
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