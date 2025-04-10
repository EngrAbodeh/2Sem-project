using System;
using System.IO;
using Avalonia.Controls;
using ReactiveUI;
using System.Reactive;
using System.Threading.Tasks;

namespace DAM_1;

public class FileViewModel : ReactiveObject
{
    private readonly FileStorageService _fileService = new();
    private readonly FileDatabaseService _dbService = new();

    public ReactiveCommand<Unit, Unit> UploadFileCommand { get; }

    public FileViewModel()
    {
        UploadFileCommand = ReactiveCommand.CreateFromTask(UploadFile);
    }

    private async Task UploadFile()
    {
        var dialog = new OpenFileDialog();
        dialog.AllowMultiple = false;
        var result = await dialog.ShowAsync(new Window());

        if (result?.Length > 0)
        {
            string filePath = result[0];
            byte[] fileData = await File.ReadAllBytesAsync(filePath);
            string fileName = Path.GetFileName(filePath);

            string storedPath = await _fileService.SaveFileAsync(fileName, fileData);
            _dbService.SaveFileMetadata(fileName, storedPath);
        }
    }
}