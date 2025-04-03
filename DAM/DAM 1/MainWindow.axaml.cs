// Importing necessary system libraries

using System;
using System.Collections.Generic; // Allows us to work with lists and collections.
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls; // Gives us access to user interface (UI) components such as buttons, text boxes, and lists.
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Npgsql;

namespace Search_and_Replace;

public partial class MainWindow : Window
{
    private readonly string connString = "Host=localhost;Port=5432;Database=2nd_sem-2-DAM;Username=2nd_sem_user;Password=Password";

    // A list of words that will be used for searching
    private List<string> items = new List<string>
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
    private void LoadFiles()
    {
        var fileDropdown = this.FindControl<ComboBox>("FileDropdown");

        using (var conn = new NpgsqlConnection(connString))
        {
            conn.Open();
            var cmd = new NpgsqlCommand("SELECT tagname FROM Tags;", conn);
            var reader = cmd.ExecuteReader();

            List<string> files = new List<string>();
            while (reader.Read())
            {
                string tag = reader.GetString(0);
                Console.WriteLine($"Loaded tag: {tag}");
                files.Add(tag);
            }

            fileDropdown.ItemsSource = files;
        }
    }
    private void SaveTags(object? sender, RoutedEventArgs e)
    {
        var fileDropdown = this.FindControl<ComboBox>("FileDropdown");
        var tagInput = this.FindControl<TextBox>("TagInput");

        if (fileDropdown.SelectedItem is string filename && !string.IsNullOrWhiteSpace(tagInput.Text))
        {
            string[] tags = tagInput.Text.Split(',', StringSplitOptions.TrimEntries);
            AddTagsToMedia(filename, tags);
        }
    }

    private void AddTagsToMedia(string filename, string[] newTags)
    {
        using (var conn = new NpgsqlConnection(connString))
        {
            conn.Open();
            Console.WriteLine($"Adding tags for file: {filename}");
            Console.WriteLine($"Tags: {string.Join(", ", newTags)}");

            // Check if filename exists in 'products'
            string checkProductQuery = "SELECT id FROM products WHERE filename = @filename;";
            using (var checkCmd = new NpgsqlCommand(checkProductQuery, conn))
            {
                checkCmd.Parameters.AddWithValue("@filename", filename);
                var productId = checkCmd.ExecuteScalar();

                if (productId == null)
                {
                    Console.WriteLine($"Error: No product found with filename '{filename}'");
                    return; // Stop execution if the product doesn't exist
                }
            }

            string query = @"
            INSERT INTO productTag (product_id, tag_id)
            SELECT p.id, t.id
            FROM products p
            JOIN tags t ON t.tagname = ANY(@newTags)
            WHERE p.filename = @filename;";

            using (var cmd = new NpgsqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@filename", filename);
                cmd.Parameters.AddWithValue("@newTags", newTags);

                int rowsAffected = cmd.ExecuteNonQuery();
                Console.WriteLine($"Rows inserted: {rowsAffected}");
            }
        }
    }
}