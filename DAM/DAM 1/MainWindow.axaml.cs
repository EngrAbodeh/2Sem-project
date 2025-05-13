// Importing necessary system libraries

using System;
using System.Collections.Generic; // Allows us to work with lists and collections.
using System.IO;
using Avalonia;
using Avalonia.Controls; // Gives us access to user interface (UI) components such as buttons, text boxes, and lists.
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Npgsql; // Allows us to work with the database
using Avalonia.Utilities; // Added for AssetLoader
using Avalonia.Platform; // Correct for 
using DAM_1;



namespace Search_and_Replace;

public partial class MainWindow : Window
{
    // The connection to the database
    private readonly string connString = "Host=localhost; Port=5432; Database=2nd_sem-2-DAM; Username=2nd_sem_user; Password=Password";

    private Image _imageDisplay; // Add this line

    // Constructor: This function is called when the application starts.
    public MainWindow()
    {
        InitializeComponent(); // This sets up the user interface (UI) using the XAML file.
        _imageDisplay = this.FindControl<Image>("ImageDisplay"); // Add this line
        ResultsList.SelectionChanged += OnResultsListSelectionChanged; // Add this line
        LoadFiles();//  Commented this out since I had problem with database. This needs to be fixed.

    }


    /// <summary>
    /// This function is triggered when the search button is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OnSearchClicked(object? sender, RoutedEventArgs e)
    {
        // Get the user input from the search box.
        string query = SearchBox.Text?.Trim() ?? "";

        // If the input is empty, show the original hardcoded items.
        if (string.IsNullOrWhiteSpace(query))
        {
            ResultsList.ItemsSource = new List<string> { "Please enter your search." };
            return;
        }

        try
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            var results = new List<string>();

            // Check if the input is a number. If it is, treat it as a product ID.
            if (int.TryParse(query, out int productId))
            {
                // SQL query to get product details and tags by product ID
                string sql = @"
                SELECT p.id, p.filename, COALESCE(string_agg(t.tagname, ', '), 'No tags') AS tags
                FROM products p
                LEFT JOIN productTag pt ON p.id = pt.product_id
                LEFT JOIN tags t ON pt.tag_id = t.id
                WHERE p.id = @id
                GROUP BY p.id, p.filename;";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", productId);

                using var idReader = cmd.ExecuteReader();

                // Read the result and format the output string
                while (idReader.Read())
                {
                    int id = idReader.GetInt32(0);
                    string filename = idReader.GetString(1);
                    string tags = idReader.IsDBNull(2) ? "No tags" : idReader.GetString(2);
                    results.Add($"ID: {id}, Filename: {filename}, Tags: {tags}");
                }
                idReader.Close(); //added this
            }

            else
            {
                //Check if input is Filename.

                // SQL query to get product details and tags by product filename
                string nameQuery = @"
                SELECT DISTINCT p.id, p.filename, COALESCE(string_agg(t.tagname, ', '), 'No tags') AS tags
                FROM products p
                LEFT JOIN productTag pt ON p.id = pt.product_id
                LEFT JOIN tags t ON pt.tag_id = t.id
                WHERE LOWER(p.filename) LIKE LOWER(@filename)
                GROUP BY p.id, p.filename; ";

                using var nameCmd = new NpgsqlCommand(nameQuery, conn);
                nameCmd.Parameters.AddWithValue("@filename", $"%{query}%");
                using var nameReader = nameCmd.ExecuteReader();

                while (nameReader.Read())
                {
                    int id = nameReader.GetInt32(0);
                    string filename = nameReader.GetString(1);
                    string tags = nameReader.IsDBNull(2) ? "No tags" : nameReader.GetString(2);
                    results.Add($"ID: {id}, Filename: {filename}, Tags: {tags}");
                }

                nameReader.Close();

                //Check if input is a Tag.

                // SQL query to get product details and tags by product Tag
                string tagQuery = @"
                SELECT DISTINCT p.id, p.filename, COALESCE(string_agg(t.tagname, ', '), 'No tags') AS tags
                FROM products p
                LEFT JOIN productTag pt ON p.id = pt.product_id
                LEFT JOIN tags t ON pt.tag_id = t.id
                WHERE LOWER(t.tagname) LIKE LOWER(@tag)
                GROUP BY p.id, p.filename; ";

                using var tagCmd = new NpgsqlCommand(tagQuery, conn);
                tagCmd.Parameters.AddWithValue("@tag", $"%{query}%");
                using var tagReader = tagCmd.ExecuteReader();

                while (tagReader.Read())
                {
                    int id = tagReader.GetInt32(0);
                    string filename = tagReader.GetString(1);
                    string tags = tagReader.IsDBNull(2) ? "No tags" : tagReader.GetString(2);
                    results.Add($"ID: {id}, Filename: {filename}, Tags: {tags}");
                }
                tagReader.Close(); // added this
            }

            if (results.Count == 0)
            {
                results.Add("No results found.");
            }

            ResultsList.ItemsSource = results;

            conn.Close();
        }
        catch (Exception ex)
        {
            ResultsList.ItemsSource = new List<string> { $"Error: {ex.Message}" };
        }

    }

    /// <summary>
    /// This function is triggered when the "Open File" button is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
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

    /// <summary>
    /// This function is triggered when the "Save File" button is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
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

    /// <summary>
    /// findes the filename and displays as a dropdown list
    /// </summary>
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
            Results_List.ItemsSource = new List<string> { $"[ERROR] Failed to load products: {ex.Message}" };
        }
    }

    /// <summary>
    /// Saves the new tag
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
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

    /// <summary>
    /// Adds the tags to the database
    /// </summary>
    /// <param name="filename"></param>
    /// <param name="newTags"></param>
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
                Results_List.ItemsSource = new List<string> { $"Error: No product found with filename '{filename}'" };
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

        Results_List.ItemsSource = new List<string> { "Tags successfully linked to the product." };
    }


    /// <summary>
    /// Handles delete button click
    /// </summary>
    private void OnDeleteAssetClicked(object? sender, RoutedEventArgs e)
    {
        var input = DeleteIdInput.Text?.Trim();

        if (!string.IsNullOrEmpty(input) && int.TryParse(input, out int assetId))
        {
            DeleteAsset(assetId);
        }
        else
        {
            Results_List.ItemsSource = new List<string> { "Please enter a valid ID." };
        }
    }

    /// <summary>
    /// Deletes an asset and its related data
    /// </summary>
    private void DeleteAsset(int assetId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        // Check if product exists
        string checkSql = "SELECT filename FROM products WHERE id = @id;";
        using var checkCmd = new NpgsqlCommand(checkSql, conn);
        checkCmd.Parameters.AddWithValue("@id", assetId);
        var filename = checkCmd.ExecuteScalar() as string;

        if (filename == null)
        {
            Results_List.ItemsSource = new List<string> { $"No product found with ID {assetId}." };
            return;
        }

        // Delete associated tags
        string deleteTagsSql = "DELETE FROM productTag WHERE product_id = @id;";
        using var deleteTagsCmd = new NpgsqlCommand(deleteTagsSql, conn);
        deleteTagsCmd.Parameters.AddWithValue("@id", assetId);
        deleteTagsCmd.ExecuteNonQuery();

        // Delete product itself
        string deleteProductSql = "DELETE FROM products WHERE id = @id;";
        using var deleteProductCmd = new NpgsqlCommand(deleteProductSql, conn);
        deleteProductCmd.Parameters.AddWithValue("@id", assetId);
        deleteProductCmd.ExecuteNonQuery();

        // Delete file from disk
        if (System.IO.File.Exists(filename)) // Changed this line
        {
            System.IO.File.Delete(filename); // Changed this line
        }

        Results_List.ItemsSource = new List<string> { $"File {filename} deleted." };
    }

    /// <summary>
    /// The hander for batch upload
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void OnUploadBatchCliked(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null)
        {
            Console.WriteLine("[ERROR] Unable to get top-level window context.");
            return;
        }

        var selectedFolder = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select Directory to Upload Files",
            AllowMultiple = false,
        });

        if (selectedFolder.Count == 0)
        {
            Console.WriteLine("[INFO] No directory selected.");
            return;
        }

        var service = new FileDatabaseService(connString);
        var folderPath = selectedFolder[0].Path.LocalPath;
        service.InsertFilesFromDirectory(folderPath);

        // Get only the name of the folder (e.g., "Images" from "C:\Projects\Assets\Images")
        var folderName = System.IO.Path.GetFileName(folderPath.TrimEnd(System.IO.Path.DirectorySeparatorChar));

        Results_List.ItemsSource = new List<string> { $"Folder '{folderName}' added." };
    }


    /// <summary>
    /// Helping with the filename dropdown
    /// </summary>
    public class ProductItem
    {
        public int Id { get; set; }
        public string Filename { get; set; }

        public override string ToString() => Filename;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OnResultsListSelectionChanged(object? sender, SelectionChangedEventArgs e) // Add this method
    {
        if (e.AddedItems.Count > 0)
        {
            string selectedResult = e.AddedItems[0]?.ToString() ?? ""; // Get the selected item text
            DisplayImage(selectedResult);
        }
    }


    /// <summary>
    /// The method for display image
    /// </summary>
    /// <param name="selectedResult"></param>
    private void DisplayImage(string selectedResult) // Add this method
    {
        // Extract the filename from the selected result string.  This is VERY important
        string filename = ExtractFilename(selectedResult);

        if (string.IsNullOrEmpty(filename))
        {
            _imageDisplay.Source = null; // Clear the image if no filename
            return;
        }

        // Construct the full image path.  You'll need to adjust this path to where your images are stored.
        string imagePath = System.IO.Path.Combine(AppContext.BaseDirectory, "DAMDatabase", "Media", filename);

        if (System.IO.File.Exists(imagePath))  // Changed this line
        {
            LoadImageFromFile(imagePath);
        }
        else
        {
            LoadImageFromResource($"avares://YourAssemblyName/Path/To/File.png\n");
        }

    }


    /// <summary>
    /// Extracting the filename
    /// </summary>
    /// <param name="resultString"></param>
    /// <returns></returns>
    private string ExtractFilename(string resultString) // Add this method
    {
        // This is a ROBUST way to extract.  Assumes "Filename: " is always before the filename.
        const string filenamePrefix = "Filename: ";
        int startIndex = resultString.IndexOf(filenamePrefix, StringComparison.OrdinalIgnoreCase);
        if (startIndex >= 0)
        {
            startIndex += filenamePrefix.Length;
            int endIndex = resultString.IndexOf(",", startIndex, StringComparison.Ordinal); //find comma
            if (endIndex > startIndex)
            {
                return resultString.Substring(startIndex, endIndex - startIndex).Trim();
            }
            else
            {
                return resultString.Substring(startIndex).Trim();
            }

        }
        return string.Empty; // Return empty if not found
    }
    private void LoadImageFromFile(string filePath) // Add this method
    {
        try
        {
            Bitmap bitmap = new Bitmap(filePath);
            _imageDisplay.Source = bitmap;
        }
        catch (Exception ex)
        {
            // Handle the error (e.g., display a message to the user)
            ResultsList.ItemsSource = new List<string> { $"Error loading image: {ex.Message}" };
            _imageDisplay.Source = null; // Clear the image or set a placeholder
        }
    }


    /// <summary>
    /// Loading the image
    /// </summary>
    /// <param name="resourcePath"></param>
    private void LoadImageFromResource(string resourcePath)  // Add this method
    {
        try
        {
            var assembly = typeof(MainWindow).Assembly; // Or any class in your assembly
            using (var stream = AssetLoader.Open(new Uri(resourcePath)))
            {
                if (stream != null)
                {
                    try
                    {
                        Bitmap bitmap = new Bitmap(stream);
                        _imageDisplay.Source = bitmap;
                    }
                    catch (Exception ex)
                    {
                        ResultsList.ItemsSource = new List<string> { $"Error loading image: {ex.Message}" };
                        _imageDisplay.Source = null;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ResultsList.ItemsSource = new List<string> { $"Exception occurred while loading resource '{resourcePath}': {ex.Message}" };
            _imageDisplay.Source = null;
        }
    }
}

