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
        // A list of words that will be used for searching
        private List<string> items = new List<string>
        {
            "Computer", "Screen", "Mobile", "Keyboard", "Mouse", "PC", "GPU", "CPU"
        };

        // Constructor: This function is called when the application starts.
        public MainWindow()
        {
            InitializeComponent(); // This sets up the user interface (UI) using the XAML file.

        // Populating the list box with initial items
        ResultsList.ItemsSource = items;

    private readonly string connString = "Host=localhost;Port=5432;Database=2nd_sem-2-DAM;Username=2nd_sem_user;Password=Password";
    public MainWindow()
    {
        InitializeComponent();
        LoadFiles();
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

        // This function is triggered when the replace button is clicked.
        private void ReplaceAll(object? sender, RoutedEventArgs e)
        {
            // Check that all text boxes exist before trying to replace text.
            if (ContentBox != null && SearchBox != null && ReplaceBox != null)
            {
                // Replaces all occurrences of the searched word with the replacement word in the text box.
                // If the searched word exists multiple times, they all will be replaced.
                ContentBox.Text = ContentBox.Text.Replace(SearchBox.Text, ReplaceBox.Text);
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
            await streamWriter.WriteLineAsync(TextBox.Text);
        }
    }
    private void LoadFiles()
    {
        var fileDropdown = this.FindControl<ComboBox>("FileDropdown");

        using (var conn = new NpgsqlConnection(connString))
        {
            conn.Open();
            var cmd = new NpgsqlCommand("SELECT filename FROM media;", conn);
            var reader = cmd.ExecuteReader();

            List<string> files = new List<string>();
            while (reader.Read())
            {
                files.Add(reader.GetString(0));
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
            string query = @"
                    UPDATE media
                    SET tags = ARRAY(
                        SELECT DISTINCT unnest(tags || @newTags)
                    )
                    WHERE filename = @filename;";

            using (var cmd = new NpgsqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@filename", filename);
                cmd.Parameters.AddWithValue("@newTags", newTags);
                cmd.ExecuteNonQuery();
            }
            conn.Close();
        }
    }
}