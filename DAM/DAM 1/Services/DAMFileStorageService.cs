using System;
using System.IO;
using System.Threading.Tasks;

public class DAMFileStorageService
{
    private readonly string _storagePath = "C:\\DAM_Storage"; // Change this to your preferred storage path.

    public DAMFileStorageService()
    {
        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    public async Task<string> SaveFileAsync(string fileName, byte[] fileData)
    {
        string filePath = Path.Combine(_storagePath, fileName);
        await File.WriteAllBytesAsync(filePath, fileData);
        return filePath;
    }

    public byte[] GetFile(string fileName)
    {
        string filePath = Path.Combine(_storagePath, fileName);
        if (File.Exists(filePath))
        {
            return File.ReadAllBytes(filePath);
        }
        throw new FileNotFoundException("File not found.");
    }

    public void DeleteFile(string fileName)
    {
        string filePath = Path.Combine(_storagePath, fileName);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}