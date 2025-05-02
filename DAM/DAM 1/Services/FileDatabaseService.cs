using System;
using System.IO;
using Dapper;
using Npgsql;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats;
using NpgsqlTypes;


namespace DAM_1;

public class FileDatabaseService
{
    /// <summary>
    /// This is the connection to the database
    /// </summary>
    private readonly string connString;
    
    /// <summary>
    /// Path to the storrage folder
    /// </summary>
    private readonly string _storagePath = "*/media";

    public FileDatabaseService(string connString)
    {
        this.connString = connString;
        CreateDatabase();
        
    }

    /// <summary>
    /// This creates the database tables and populate it with data
    /// </summary>
    private void CreateDatabase()
    {
        using (var conn = new NpgsqlConnection(connString))
        {
            conn.Open();

            string createTableQuery = @"
                    CREATE TABLE if NOT EXISTS products (
                        id SERIAL PRIMARY KEY,
                        filename TEXT NOT NULL UNIQUE,
                        dimensionSize TEXT NOT NULL,
                        type TEXT NOT NULL,
                        upload_timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        path TEXT NOT NULL,
                        metadata JSONB DEFAULT '{}',
                        transformations JSONB DEFAULT '{}'
                    );

                    CREATE TABLE if NOT EXISTS  tags (
                        id SERIAL PRIMARY KEY,
                        tagname TEXT UNIQUE
                    );

                    CREATE TABLE  if NOT EXISTS productTag (
                        product_id INT NOT NULL REFERENCES products(id),
                        tag_id INT NOT NULL REFERENCES tags(id),
                        PRIMARY KEY (product_id, tag_id)
                    );";

            using (var cmd = new NpgsqlCommand(createTableQuery, conn))
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine("Tables created.");
            }

            string insertDataInProductsQuery = @"
                    INSERT INTO products (filename, dimensionSize, type, path, metadata) VALUES
                        ('Logitech_G_Pro_X_Superlight', '600x600', 'image/png', '/media/Logitech_G_Pro_X_Superlight.png', '{}'),
                        ('Razer_DeathAdder_V3_Pro', '600x600', 'image/png', '/media/Razer_DeathAdder_V3_Pro.png', '{}'),
                        ('SteelSeries_Apex_Pro_TKL', '350x286', 'image/png', '/media/SteelSeries_Apex_Pro_TKL.png', '{}'),
                        ('Corsair_K70_RGB_MK.2', '1024x1024', 'image/png', '/media/Corsair_K70_RGB_MK.2.png', '{}'),
                        ('ASUS_ROG_Swift_PG259QN', '284x284', 'image/png', '/media/ASUS_ROG_Swift_PG259QN.png', '{}'),
                        ('LG_UltraGear_27GN950', '400x500', 'image/png', '/media/LG_UltraGear_27GN950.png', '{}'),
                        ('NVIDIA_GeForce_RTX_4090', '1788x1610', 'image/png', '/media/NVIDIA_GeForce_RTX_4090.png', '{}'),
                        ('AMD_Radeon_RX_7900_XTX', '640x640', 'image/png', '/media/AMD_Radeon_RX_7900_XTX.png', '{}'),
                        ('ASUS_ROG_Strix_G16', '600x600', 'image/png', '/media/ASUS_ROG_Strix_G16.png', '{}'),
                        ('MSI_Raider_GE78_HX', '1000x649', 'image/png', '/media/MSI_Raider_GE78_HX.png', '{}'),
                        ('Apple_MacBook_Air_M2', '1080x1080', 'image/png', '/media/Apple_MacBook_Air_M2.png', '{}'),
                        ('Dell_XPS_13', '541x320', 'image/png', '/media/Dell_XPS_13.png', '{}'),
                        ('Samsung_QN90C_Neo_QLED', '600x600', 'image/png', '/media/Samsung_QN90C_Neo_QLED.png', '{}'),
                        ('LG_OLED_C3', '600x600', 'image/png', '/media/LG_OLED_C3.png', '{}'),
                        ('Intel_Core_i9-13900K', '700x700', 'image/png', '/media/Intel_Core_i9-13900K.png', '{}'),
                        ('AMD_Ryzen_9_7950X', '828x534', 'image/png', '/media/AMD_Ryzen_9_7950X.png', '{}'),
                        ('Corsair_Vengeance_32GB_DDR5', '828x828', 'image/png', '/media/Corsair_Vengeance_32GB_DDR5.png', '{}'),
                        ('G.Skill_Trident_Z5_RGB_32GB', '828x444', 'image/png', '/media/G.Skill_Trident_Z5_RGB_32GB.png', '{}'),
                        ('ASUS_ROG_Strix_Z790-E', '2000x2000', 'image/png', '/media/ASUS_ROG_Strix_Z790-E.png', '{}'),
                        ('MSI_MEG_X670E_Ace', '550x619', 'image/png', '/media/MSI_MEG_X670E_Ace.png', '{}'),
                        ('Lian_Li_O11_Dynamic_EVO', '794x726', 'image/png', '/media/Lian_Li_O11_Dynamic_EVO.png', '{}'),
                        ('NZXT_H7_Flow', '828x828', 'image/png', '/media/NZXT_H7_Flow.png', '{}'),
                        ('Dell_XPS_Desktop', '235x402', 'image/png', '/media/Dell_XPS_Desktop.png', '{}'),
                        ('HP_Omen_45L', '319x307', 'image/png', '/media/HP_Omen_45L.png', '{}') 
                    ON CONFLICT (filename) DO UPDATE SET
                        dimensionSize = EXCLUDED.dimensionSize,
                        type = EXCLUDED.type,
                        path = EXCLUDED.path,
                        metadata = EXCLUDED.metadata,
                        transformations = EXCLUDED.transformations;";

            using (var cmd = new NpgsqlCommand(insertDataInProductsQuery, conn))
            {
                cmd.ExecuteNonQuery();
            }

            string insertDataInTagsQuery = @"
                    INSERT INTO tags (tagname) VALUES
                        ('Desktop'), ('Mouse'), ('Keyboard'), ('Laptop'), ('Gaming'),
                        ('School'), ('Monitor'), ('Component'), ('Graphics card'),
                        ('Processor'), ('RAM'), ('Motherboard'), ('Cases'), ('White'), ('Black')
                    ON CONFLICT (tagname) DO NOTHING;";

            using (var cmd = new NpgsqlCommand(insertDataInTagsQuery, conn))
            {
                cmd.ExecuteNonQuery();
            }

            string insertDataInProductTagQuery = @"

                    INSERT INTO productTag (product_id, tag_id) VALUES
                         -- Mice
                         ((SELECT id FROM products WHERE filename = 'Logitech_G_Pro_X_Superlight'), (SELECT id FROM tags WHERE tagname = 'Mouse')),
                         ((SELECT id FROM products WHERE filename = 'Razer_DeathAdder_V3_Pro'), (SELECT id FROM tags WHERE tagname = 'Mouse')),

                         -- Keyboards
                         ((SELECT id FROM products WHERE filename = 'SteelSeries_Apex_Pro_TKL'), (SELECT id FROM tags WHERE tagname = 'Keyboard')),
                         ((SELECT id FROM products WHERE filename = 'Corsair_K70_RGB_MK.2'), (SELECT id FROM tags WHERE tagname = 'Keyboard')),

                         -- Monitors
                         ((SELECT id FROM products WHERE filename = 'ASUS_ROG_Swift_PG259QN'), (SELECT id FROM tags WHERE tagname = 'Monitor')),
                         ((SELECT id FROM products WHERE filename = 'LG_UltraGear_27GN950'), (SELECT id FROM tags WHERE tagname = 'Monitor')),

                         -- Graphics Cards
                         ((SELECT id FROM products WHERE filename = 'NVIDIA_GeForce_RTX_4090'), (SELECT id FROM tags WHERE tagname = 'Graphics card')),
                         ((SELECT id FROM products WHERE filename = 'AMD_Radeon_RX_7900_XTX'), (SELECT id FROM tags WHERE tagname = 'Graphics card')),

                         -- Laptops
                         ((SELECT id FROM products WHERE filename = 'ASUS_ROG_Strix_G16'), (SELECT id FROM tags WHERE tagname = 'Laptop')),
                         ((SELECT id FROM products WHERE filename = 'MSI_Raider_GE78_HX'), (SELECT id FROM tags WHERE tagname = 'Laptop')),
                         ((SELECT id FROM products WHERE filename = 'Apple_MacBook_Air_M2'), (SELECT id FROM tags WHERE tagname = 'Laptop')),
                         ((SELECT id FROM products WHERE filename = 'Dell_XPS_13'), (SELECT id FROM tags WHERE tagname = 'Laptop')),
    
                         -- Processors
                         ((SELECT id FROM products WHERE filename = 'Intel_Core_i9-13900K'), (SELECT id FROM tags WHERE tagname = 'Processor')),
                         ((SELECT id FROM products WHERE filename = 'AMD_Ryzen_9_7950X'), (SELECT id FROM tags WHERE tagname = 'Processor')),

                         -- RAM
                         ((SELECT id FROM products WHERE filename = 'Corsair_Vengeance_32GB_DDR5'), (SELECT id FROM tags WHERE tagname = 'RAM')),
                         ((SELECT id FROM products WHERE filename = 'G.Skill_Trident_Z5_RGB_32GB'), (SELECT id FROM tags WHERE tagname = 'RAM')),

                         -- Motherboards
                         ((SELECT id FROM products WHERE filename = 'ASUS_ROG_Strix_Z790-E'), (SELECT id FROM tags WHERE tagname = 'Motherboard')),
                         ((SELECT id FROM products WHERE filename = 'MSI_MEG_X670E_Ace'), (SELECT id FROM tags WHERE tagname = 'Motherboard')),

                         -- PC Cases
                         ((SELECT id FROM products WHERE filename = 'Lian_Li_O11_Dynamic_EVO'), (SELECT id FROM tags WHERE tagname = 'Cases')),
                         ((SELECT id FROM products WHERE filename = 'NZXT_H7_Flow'), (SELECT id FROM tags WHERE tagname = 'Cases')),

                         -- Desktops
                         ((SELECT id FROM products WHERE filename = 'Dell_XPS_Desktop'), (SELECT id FROM tags WHERE tagname = 'Desktop')),
                         ((SELECT id FROM products WHERE filename = 'HP_Omen_45L'), (SELECT id FROM tags WHERE tagname = 'Desktop')),

                         -- Additional Tags (Gaming, School, Color)
                         ((SELECT id FROM products WHERE filename = 'Logitech_G_Pro_X_Superlight'), (SELECT id FROM tags WHERE tagname = 'Gaming')),
                         ((SELECT id FROM products WHERE filename = 'Corsair_K70_RGB_MK.2'), (SELECT id FROM tags WHERE tagname = 'Gaming')),
                         ((SELECT id FROM products WHERE filename = 'ASUS_ROG_Swift_PG259QN'), (SELECT id FROM tags WHERE tagname = 'Gaming')),
                         ((SELECT id FROM products WHERE filename = 'Apple_MacBook_Air_M2'), (SELECT id FROM tags WHERE tagname = 'School')),
                         ((SELECT id FROM products WHERE filename = 'Dell_XPS_13'), (SELECT id FROM tags WHERE tagname = 'School')),
                         ((SELECT id FROM products WHERE filename = 'Lian_Li_O11_Dynamic_EVO'), (SELECT id FROM tags WHERE tagname = 'White')),
                         ((SELECT id FROM products WHERE filename = 'NZXT_H7_Flow'), (SELECT id FROM tags WHERE tagname = 'Black'));";


            using (var cmd = new NpgsqlCommand(insertDataInProductTagQuery, conn))
            {
                cmd.ExecuteNonQuery();
            }
            conn.Close();
        }

    }


    /// <summary>
    /// Saves the Metadata in the database
    /// </summary>
    /// <param name="fileName"> The name of the file</param>
    /// <param name="filePath"> The path to the file</param>
    public void SaveFileMetadata(string fileName, string filePath)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Execute(@"
        INSERT INTO products (filename, dimensionSize, type, path, metadata, transformations)
        VALUES (@FileName, @DimensionSize, @Type, @Path, '{}'::jsonb, '{}'::jsonb)
        ON CONFLICT (filename) DO UPDATE 
        SET path = EXCLUDED.path;",
        new
        {
            FileName = fileName,
            DimensionSize = GetImageDimensions(filePath),
            Type = GetMimeType(Path.GetExtension(filePath)),
            Path = filePath
        });
    }


    //public string GetFilePathById(int id)
    //{
    //    using var connection = new NpgsqlConnection(connString);
    //    return connection.QueryFirstOrDefault<string>(
    //        "SELECT path FROM products WHERE id = @Id", new { Id = id });
    //}

    //public void DeleteFile(int id)
    //{
    //    string filePath = GetFilePathById(id);
    //    if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
    //    {
    //        File.Delete(filePath);
    //    }

    //    using var connection = new NpgsqlConnection(connString);
    //    connection.Execute("DELETE FROM products WHERE id = @Id", new { Id = id });
    //}

    //public void RenameFile(int id, string newFileName)
    //{
    //    string oldFilePath = GetFilePathById(id);
    //    if (!string.IsNullOrEmpty(oldFilePath) && File.Exists(oldFilePath))
    //    {
    //        string newFilePath = Path.Combine(_storagePath, newFileName);
    //        File.Move(oldFilePath, newFilePath);

    //        using var connection = new NpgsqlConnection(connString);
    //        connection.Execute(@"
    //        UPDATE products 
    //        SET filename = @FileName, path = @Path 
    //        WHERE id = @Id",
    //            new { FileName = newFileName, Path = newFilePath, Id = id });
    //    }
    //}

    //public void MoveFile(int id, string newDirectory)
    //{
    //    string oldFilePath = GetFilePathById(id);
    //    if (!string.IsNullOrEmpty(oldFilePath) && File.Exists(oldFilePath))
    //    {
    //        string newDirectoryPath = Path.Combine(_storagePath, newDirectory);
    //        if (!Directory.Exists(newDirectoryPath))
    //        {
    //            Directory.CreateDirectory(newDirectoryPath);
    //        }

    //        string newFilePath = Path.Combine(newDirectoryPath, Path.GetFileName(oldFilePath));
    //        File.Move(oldFilePath, newFilePath);

    //        using var connection = new NpgsqlConnection(connString);
    //        connection.Execute("UPDATE products SET path = @Path WHERE id = @Id",
    //            new { Path = newFilePath, Id = id });
    //    }
    //}

    /// <summary>
    /// Funktion that inserts a batch af data in the database
    /// </summary>
    /// <param name="relativePath"> For when you dont know the full path</param>
    public void InsertFilesFromDirectory(string relativePath)
    {
        string absolutePath = Path.GetFullPath(relativePath);

        if (!Directory.Exists(absolutePath))
        {
            Console.WriteLine($"Directory not found: {absolutePath}");
            return;
        }

        using (var conn = new NpgsqlConnection(connString))
        {
            conn.Open();

            string[] files = Directory.GetFiles(absolutePath);
            foreach (var file in files)
            {
                FileInfo fileInfo = new FileInfo(file);
                string fileType = GetMimeType(fileInfo.Extension);
                string dimensionSize = GetImageDimensions(file);

                string query = @"
                        INSERT INTO products (filename, dimensionSize, type, path, metadata, transformations)
                        VALUES (@filename, @dimensionSize, @type, @path, @metadata, @transformations);";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@filename", fileInfo.Name);
                    cmd.Parameters.AddWithValue("@dimensionSize", dimensionSize);
                    cmd.Parameters.AddWithValue("@type", fileType);
                    cmd.Parameters.AddWithValue("@path", Path.Combine("media", fileInfo.Name));
                    cmd.Parameters.Add("@metadata", NpgsqlTypes.NpgsqlDbType.Jsonb).Value = "{}";
                    cmd.Parameters.Add("@transformations", NpgsqlTypes.NpgsqlDbType.Jsonb).Value = "{}";

                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error inserting {fileInfo.Name}: {ex.Message}");
                    }
                }
            }
            conn.Close();
        }
    }

    /// <summary>
    /// Finds the dimansions of the image
    /// </summary>
    /// <param name="filePath"></param>
    /// <returns></returns>
    private string GetImageDimensions(string filePath)
    {
        try
        {
            using (Image image = Image.Load(filePath))
            {
                return $"{image.Width}x{image.Height}"; // e.g., "1920x1080"
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading image: {ex.Message}");
            return "UNKNOWN"; // Fallback value if an error occurs
        }
    }


    /// <summary>
    /// Finds the file type
    /// </summary>
    /// <param name="extension"></param>
    /// <returns></returns>
    private string GetMimeType(string extension)
    {
        return extension.ToLower() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".mp4" => "video/mp4",
            _ => "application/octet-stream"
        };
    }
}