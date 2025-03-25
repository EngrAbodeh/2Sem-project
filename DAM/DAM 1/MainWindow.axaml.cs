using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace DAM_1;

public partial class MainWindow : Window
{
    private ListBox ResultsList;
    private TextBox SearchBox;
    
    private List<string> items = new List<string> {"Computer","Screen","Mobile","Keyboard","Mouse","PC","GPU","CPU"};
    
    public MainWindow()
    {
        InitializeComponent();
        ResultsList = this.FindControl<ListBox>("ResultsList");
        SearchBox = this.FindControl<TextBox>("SearchBox");
        
        // Loads all items
        ResultsList.Items = items;
    }

    private void InitializeComponent()
    {
        throw new NotImplementedException();
    }

    private void OnSearchClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        // If the search box is empty we use ? to throw a null, so the code wont crash
        // Trim is to remove any extra spaces in the string
        // To.Lower is to ensure the search box will be case-insensetiv
        // ?? ensures if the whole expression if null we use ""(empty string) instead
        string query = SearchBox.Text?.Trim().ToLower() ?? "";
        if (string.IsNullOrWhiteSpace(query))
        {
            ResultsList.Items = items; // shows all items if search box is empty
        }
        else 
        {
            ResultsList.Items = items.Where(i => i.ToLower().Contains(query)).ToList(); 
        }
        // Filerts items to keep those only inside query
        // uses .ToLower() to ensure the search box is case-insensitive.
        // Converts the result to a list before assigning it to ResultsItem.Items.
        // i => i.ToLower().Contains(query)) is an lambda expression that defines the condition
    }
    
    private void Control_OnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void ReplaceAll(object? sender, RoutedEventArgs e)
    {
        TextBox.Text = TextBox.Text.Replace(Search.Text, Replace.Text);
    }

    private async void OpenFile (object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);

        // Start async operation to open the dialog.
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open Text File",
            AllowMultiple = false
        });

        if (files.Count >= 1)
        {
            // Open reading stream from the first file.
            await using var stream = await files[0].OpenReadAsync();
            using var streamReader = new StreamReader(stream);
            // Reads all the content of file as a text.
            var fileContent = await streamReader.ReadToEndAsync();
            TextBox.Text = fileContent; 
        }
    }

    private async void SaveFile(object? sender, RoutedEventArgs e)
    {
        // Get top level from the current control. Alternatively, you can use Window reference instead.
        var topLevel = TopLevel.GetTopLevel(this);

        // Start async operation to open the dialog.
        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Text File"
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
}