using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Npgsql;

namespace Search_and_Replace.Search_and_Replace;

public partial class MainWindow : Window
{
    private readonly string connString = "Host=localhost;Port=5432;Database=2nd_sem-2-DAM;Username=2nd_sem_user;Password=Password";
    public MainWindow()
    {
        InitializeComponent();
        LoadFiles();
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