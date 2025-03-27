using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DAM_1.Models
{
    public class AssetManager
    {
        private List<Asset> assets = new List<Asset>();
        private readonly string filePath = "assets.json";

        public AssetManager()
        {
            LoadAssets();
        }

        // ==============================
        // Console (CLI) Methods
        // ==============================

        public void UploadAsset()
        {
            Console.Write("Enter asset name: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Asset name cannot be empty.");
                Pause();
                return;
            }

            Console.Write("Enter tags (comma separated): ");
            string? tagsInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(tagsInput))
            {
                Console.WriteLine("Tags cannot be empty.");
                Pause();
                return;
            }

            List<string> tags = tagsInput.Split(',').Select(t => t.Trim()).ToList();
            Asset asset = new Asset(name, tags);
            assets.Add(asset);
            SaveAssets();

            Console.WriteLine("Asset uploaded successfully!");
            Pause();
        }

        public void ListAssets()
        {
            Console.WriteLine("=== List of Assets ===");
            if (assets.Count == 0)
            {
                Console.WriteLine("No assets found.");
            }
            else
            {
                foreach (var asset in assets)
                {
                    asset.Display();
                }
            }
            Pause();
        }

        public void SearchAssets()
        {
            Console.Write("Enter keyword to search (name or tag): ");
            string? keyword = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                Console.WriteLine("Keyword cannot be empty.");
                Pause();
                return;
            }

            var results = assets.Where(a =>
                a.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                a.Tags.Any(tag => tag.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            Console.WriteLine("=== Search Results ===");
            if (results.Count == 0)
            {
                Console.WriteLine("No assets found.");
            }
            else
            {
                foreach (var asset in results)
                {
                    asset.Display();
                }
            }
            Pause();
        }

        public void RenameAsset()
        {
            Console.Write("Enter UUID of asset to rename: ");
            string? uuidInput = Console.ReadLine();
            if (!Guid.TryParse(uuidInput, out Guid uuid))
            {
                Console.WriteLine("Invalid UUID format.");
                Pause();
                return;
            }

            var asset = assets.FirstOrDefault(a => a.UUID == uuid);
            if (asset == null)
            {
                Console.WriteLine("Asset not found.");
                Pause();
                return;
            }

            Console.Write("Enter new name: ");
            string? newName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newName))
            {
                Console.WriteLine("Name cannot be empty.");
                Pause();
                return;
            }

            asset.Name = newName;
            SaveAssets();
            Console.WriteLine("Asset renamed successfully.");
            Pause();
        }

        public void DeleteAsset()
        {
            Console.Write("Enter UUID of asset to delete: ");
            string? uuidInput = Console.ReadLine();
            if (!Guid.TryParse(uuidInput, out Guid uuid))
            {
                Console.WriteLine("Invalid UUID format.");
                Pause();
                return;
            }

            var asset = assets.FirstOrDefault(a => a.UUID == uuid);
            if (asset == null)
            {
                Console.WriteLine("Asset not found.");
                Pause();
                return;
            }

            assets.Remove(asset);
            SaveAssets();
            Console.WriteLine("Asset deleted successfully.");
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        // ==============================
        // Avalonia GUI Methods
        // ==============================

        public void UploadAssetViaGUI(string name, List<string> tags)
        {
            Asset asset = new Asset(name, tags);
            assets.Add(asset);
            SaveAssets();
        }

        public List<AssetDisplay> SearchAssetsViaGUI(string keyword)
        {
            return assets
                .Where(a => a.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            a.Tags.Any(tag => tag.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .Select(a => new AssetDisplay
                {
                    Name = a.Name,
                    TagsFormatted = string.Join(", ", a.Tags)
                })
                .ToList();
        }

        public List<AssetDisplay> GetAllAssetsForGUI()
        {
            return assets
                .Select(a => new AssetDisplay
                {
                    Name = a.Name,
                    TagsFormatted = string.Join(", ", a.Tags)
                })
                .ToList();
        }

        // ==============================
        // Persistence (Save & Load)
        // ==============================

        private void SaveAssets()
        {
            var json = JsonSerializer.Serialize(assets, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        private void LoadAssets()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                assets = JsonSerializer.Deserialize<List<Asset>>(json) ?? new List<Asset>();
            }
        }
    }

    // ==============================
    // Helper Class for GUI Display
    // ==============================
    public class AssetDisplay
    {
        public string Name { get; set; } = "";
        public string TagsFormatted { get; set; } = "";
    }
}
