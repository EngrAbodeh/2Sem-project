// Importing necessary system libraries

using System; 
using System.Collections.Generic; // Allows us to work with lists and collections.
using System.IO; 
using System.Linq; 
using Avalonia; 
using Avalonia.Controls; // Gives us access to user interface (UI) components such as buttons, text boxes, and lists.
using Avalonia.Interactivity; 
using Avalonia.Platform.Storage; 

namespace Search_and_Replace 
{
    public partial class MainWindow : Window
    {
        // Declaring the UI elements
        private ListBox ResultsList; // This will be used to display the search results.
        private TextBox SearchBox; // This will allow the user to enter the word they want to search for.
        private TextBox ReplaceBox; // This will allow the user to enter the word they want to replace the searched word with.
        private TextBox ContentBox; // This will be used to display and edit the text from a file.

        // A list of words that will be used for searching
        private List<string> items = new List<string>
        {
            "Computer", "Screen", "Mobile", "Keyboard", "Mouse", "PC", "GPU", "CPU"
        };

        // Constructor: This function is called when the application starts.
        public MainWindow()
        {
            InitializeComponent(); // This sets up the user interface (UI) using the XAML file.

            // Finding and linking UI elements from the XAML file
            ResultsList = this.FindControl<ListBox>("ResultsList"); // Gets the list box from the UI.
            SearchBox = this.FindControl<TextBox>("SearchBox"); // Gets the search box from the UI.
            ReplaceBox = this.FindControl<TextBox>("ReplaceBox"); // Gets the replace box from the UI.
            ContentBox = this.FindControl<TextBox>("ContentBox"); // Gets the content box from the UI.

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
            var topLevel = TopLevel.GetTopLevel(this);

            // Open the save file dialog for the user to choose a location.
            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Text File" // The title of the dialog window.
            });

            // If the user selected a file location:
            if (file is not null)
            {
                // Open the file for writing.
                await using var stream = await file.OpenWriteAsync();
                using var streamWriter = new StreamWriter(stream);

                // Write the content of the text box into the file.
                if (ContentBox != null)
                {
                    await streamWriter.WriteLineAsync(ContentBox.Text);
                }
            }
        }
    }
}
