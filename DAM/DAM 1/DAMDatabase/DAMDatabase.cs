using Npgsql;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.IO;

namespace DAM_1
{
    public class DAMDatabase
    {
        private readonly string connString = "Host=localhost;Port=5432;Database=2nd_sem-2-DAM;Username=2nd_sem_user;Password=Password";

        public void StartDatabase()
        {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string createTableQuery = @"
                    CREATE TABLE if NOT EXISTS products (
                        id SERIAL PRIMARY KEY,
                        filename TEXT NOT NULL,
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
                        ('Logitech_G_Pro_X_Superlight.png', '600x600', 'image/png', '/media/Logitech_G_Pro_X_Superlight.png', '{}'),
                        ('Razer_DeathAdder_V3_Pro.png', '600x600', 'image/png', '/media/Razer_DeathAdder_V3_Pro.png', '{}'),
                        ('SteelSeries_Apex_Pro_TKL.png', '350x286', 'image/png', '/media/SteelSeries_Apex_Pro_TKL.png', '{}'),
                        ('Corsair_K70_RGB_MK.2.png', '1024x1024', 'image/png', '/media/Corsair_K70_RGB_MK.2.png', '{}'),
                        ('ASUS_ROG_Swift_PG259QN.png', '284x284', 'image/png', '/media/ASUS_ROG_Swift_PG259QN.png', '{}'),
                        ('LG_UltraGear_27GN950.png', '400x500', 'image/png', '/media/LG_UltraGear_27GN950.png', '{}'),
                        ('NVIDIA_GeForce_RTX_4090.png', '1788x1610', 'image/png', '/media/NVIDIA_GeForce_RTX_4090.png', '{}'),
                        ('AMD_Radeon_RX_7900_XTX.png', '640x640', 'image/png', '/media/AMD_Radeon_RX_7900_XTX.png', '{}'),
                        ('ASUS_ROG_Strix_G16.png', '600x600', 'image/png', '/media/ASUS_ROG_Strix_G16.png', '{}'),
                        ('MSI_Raider_GE78_HX.png', '1000x649', 'image/png', '/media/MSI_Raider_GE78_HX.png', '{}'),
                        ('Apple_MacBook_Air_M2.png', '1080x1080', 'image/png', '/media/Apple_MacBook_Air_M2.png', '{}'),
                        ('Dell_XPS_13.png', '541x320', 'image/png', '/media/Dell_XPS_13.png', '{}'),
                        ('Samsung_QN90C_Neo_QLED.png', '600x600', 'image/png', '/media/Samsung_QN90C_Neo_QLED.png', '{}'),
                        ('LG_OLED_C3.png', '600x600', 'image/png', '/media/LG_OLED_C3.png', '{}'),
                        ('Intel_Core_i9-13900K.png', '700x700', 'image/png', '/media/Intel_Core_i9-13900K.png', '{}'),
                        ('AMD_Ryzen_9_7950X.png', '828x534', 'image/png', '/media/AMD_Ryzen_9_7950X.png', '{}'),
                        ('Corsair_Vengeance_32GB_DDR5.png', '828x828', 'image/png', '/media/Corsair_Vengeance_32GB_DDR5.png', '{}'),
                        ('G.Skill_Trident_Z5_RGB_32GB.png', '828x444', 'image/png', '/media/G.Skill_Trident_Z5_RGB_32GB.png', '{}'),
                        ('ASUS_ROG_Strix_Z790-E.png', '2000x2000', 'image/png', '/media/ASUS_ROG_Strix_Z790-E.png', '{}'),
                        ('MSI_MEG_X670E_Ace.png', '550x619', 'image/png', '/media/MSI_MEG_X670E_Ace.png', '{}'),
                        ('Lian_Li_O11_Dynamic_EVO.png', '794x726', 'image/png', '/media/Lian_Li_O11_Dynamic_EVO.png', '{}'),
                        ('NZXT_H7_Flow.png', '828x828', 'image/png', '/media/NZXT_H7_Flow.png', '{}'),
                        ('Dell_XPS_Desktop.png', '235x402', 'image/png', '/media/Dell_XPS_Desktop.png', '{}'),
                        ('HP_Omen_45L.png', '319x307', 'image/png', '/media/HP_Omen_45L.png', '{}');";

                    using (var cmd = new NpgsqlCommand(insertDataInProductsQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string insertDataInTagsQuery = @"
                    INSERT INTO tags (tagname) VALUES
                        ('Desktop'), ('Mouse'), ('Keyboard'), ('Laptop'), ('Gaming'),
                        ('School'), ('Monitor'), ('Component'), ('Graphics card'),
                        ('Processor'), ('RAM'), ('Motherboard'), ('Cases'), ('White'), ('Black');";

                    using (var cmd = new NpgsqlCommand(insertDataInTagsQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string insertDataInProductTagQuery = @"

                    INSERT INTO productTag (product_id, tag_id) VALUES
                        -- Mice
                        ((SELECT id FROM products WHERE filename = 'Logitech_G_Pro_X_Superlight.png'), (SELECT id FROM tags WHERE tagname = 'Mouse')),
                        ((SELECT id FROM products WHERE filename = 'Razer_DeathAdder_V3_Pro.png'), (SELECT id FROM tags WHERE tagname = 'Mouse')),

                        -- Keyboards
                        ((SELECT id FROM products WHERE filename = 'SteelSeries_Apex_Pro_TKL.png'), (SELECT id FROM tags WHERE tagname = 'Keyboard')),
                        ((SELECT id FROM products WHERE filename = 'Corsair_K70_RGB_MK.2.png'), (SELECT id FROM tags WHERE tagname = 'Keyboard')),

                        -- Monitors
                        ((SELECT id FROM products WHERE filename = 'ASUS_ROG_Swift_PG259QN.png'), (SELECT id FROM tags WHERE tagname = 'Monitor')),
                        ((SELECT id FROM products WHERE filename = 'LG_UltraGear_27GN950.png'), (SELECT id FROM tags WHERE tagname = 'Monitor')),

                        -- Graphics Cards
                        ((SELECT id FROM products WHERE filename = 'NVIDIA_GeForce_RTX_4090.png'), (SELECT id FROM tags WHERE tagname = 'Graphics card')),
                        ((SELECT id FROM products WHERE filename = 'AMD_Radeon_RX_7900_XTX.png'), (SELECT id FROM tags WHERE tagname = 'Graphics card')),

                        -- Laptops
                        ((SELECT id FROM products WHERE filename = 'ASUS_ROG_Strix_G16.png'), (SELECT id FROM tags WHERE tagname = 'Laptop')),
                        ((SELECT id FROM products WHERE filename = 'MSI_Raider_GE78_HX.png'), (SELECT id FROM tags WHERE tagname = 'Laptop')),
                        ((SELECT id FROM products WHERE filename = 'Apple_MacBook_Air_M2.png'), (SELECT id FROM tags WHERE tagname = 'Laptop')),
                        ((SELECT id FROM products WHERE filename = 'Dell_XPS_13.png'), (SELECT id FROM tags WHERE tagname = 'Laptop')),
    
                        -- Processors
                        ((SELECT id FROM products WHERE filename = 'Intel_Core_i9-13900K.png'), (SELECT id FROM tags WHERE tagname = 'Processor')),
                        ((SELECT id FROM products WHERE filename = 'AMD_Ryzen_9_7950X.png'), (SELECT id FROM tags WHERE tagname = 'Processor')),

                        -- RAM
                        ((SELECT id FROM products WHERE filename = 'Corsair_Vengeance_32GB_DDR5.png'), (SELECT id FROM tags WHERE tagname = 'RAM')),
                        ((SELECT id FROM products WHERE filename = 'G.Skill_Trident_Z5_RGB_32GB.png'), (SELECT id FROM tags WHERE tagname = 'RAM')),

                        -- Motherboards
                        ((SELECT id FROM products WHERE filename = 'ASUS_ROG_Strix_Z790-E.png'), (SELECT id FROM tags WHERE tagname = 'Motherboard')),
                        ((SELECT id FROM products WHERE filename = 'MSI_MEG_X670E_Ace.png'), (SELECT id FROM tags WHERE tagname = 'Motherboard')),

                        -- PC Cases
                        ((SELECT id FROM products WHERE filename = 'Lian_Li_O11_Dynamic_EVO.png'), (SELECT id FROM tags WHERE tagname = 'Cases')),
                        ((SELECT id FROM products WHERE filename = 'NZXT_H7_Flow.png'), (SELECT id FROM tags WHERE tagname = 'Cases')),

                        -- Desktops
                        ((SELECT id FROM products WHERE filename = 'Dell_XPS_Desktop.png'), (SELECT id FROM tags WHERE tagname = 'Desktop')),
                        ((SELECT id FROM products WHERE filename = 'HP_Omen_45L.png'), (SELECT id FROM tags WHERE tagname = 'Desktop')),

                        -- Additional Tags (Gaming, School, Color)
                        ((SELECT id FROM products WHERE filename = 'Logitech_G_Pro_X_Superlight.png'), (SELECT id FROM tags WHERE tagname = 'Gaming')),
                        ((SELECT id FROM products WHERE filename = 'Corsair_K70_RGB_MK.2.png'), (SELECT id FROM tags WHERE tagname = 'Gaming')),
                        ((SELECT id FROM products WHERE filename = 'ASUS_ROG_Swift_PG259QN.png'), (SELECT id FROM tags WHERE tagname = 'Gaming')),
                        ((SELECT id FROM products WHERE filename = 'Apple_MacBook_Air_M2.png'), (SELECT id FROM tags WHERE tagname = 'School')),
                        ((SELECT id FROM products WHERE filename = 'Dell_XPS_13.png'), (SELECT id FROM tags WHERE tagname = 'School')),
                        ((SELECT id FROM products WHERE filename = 'Lian_Li_O11_Dynamic_EVO.png'), (SELECT id FROM tags WHERE tagname = 'White')),
                        ((SELECT id FROM products WHERE filename = 'NZXT_H7_Flow.png'), (SELECT id FROM tags WHERE tagname = 'Black'));";


                    using (var cmd = new NpgsqlCommand(insertDataInProductTagQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
                               
            }
        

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
}
