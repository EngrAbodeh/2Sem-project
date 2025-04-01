using Npgsql;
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
                    DROP TABLE IF EXISTS productTag;
                    DROP TABLE IF EXISTS tags;
                    DROP TABLE IF EXISTS products;

                    CREATE TABLE products (
                        id SERIAL PRIMARY KEY,
                        filename TEXT NOT NULL,
                        size BIGINT NOT NULL,
                        type TEXT NOT NULL,
                        upload_timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        path TEXT NOT NULL,
                        metadata JSONB DEFAULT '{}',
                        transformations JSONB DEFAULT '{}'
                    );

                    CREATE TABLE tags (
                        id SERIAL PRIMARY KEY,
                        tagname TEXT NOT NULL UNIQUE
                    );

                    CREATE TABLE productTag (
                        product_id INT NOT NULL REFERENCES products(id) ON DELETE CASCADE,
                        tag_id INT NOT NULL REFERENCES tags(id) ON DELETE CASCADE,
                        PRIMARY KEY (product_id, tag_id)
                    );";

                using (var cmd = new NpgsqlCommand(createTableQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string insertDataInTableQuery = @"
                    INSERT INTO products (filename, size, type, path, metadata) VALUES
                        ('Logitech_G_Pro_X_Superlight.png', 46000, 'image/png', '/media/Logitech_G_Pro_X_Superlight.png', '{}'),
                        ('Razer_DeathAdder_V3_Pro.png', 62000, 'image/png', '/media/Razer_DeathAdder_V3_Pro.png', '{}'),
                        ('SteelSeries_Apex_Pro_TKL.png', 72000, 'image/png', '/media/SteelSeries_Apex_Pro_TKL.png', '{}'),
                        ('Corsair_K70_RGB_MK.2.png', 44000, 'image/png', '/media/Corsair_K70_RGB_MK.2.png', '{}'),
                        ('ASUS_ROG_Swift_PG259QN.png', 88000, 'image/png', '/media/ASUS_ROG_Swift_PG259QN.png', '{}'),
                        ('LG_UltraGear_27GN950.png', 74000, 'image/png', '/media/LG_UltraGear_27GN950.png', '{}'),
                        ('NVIDIA_GeForce_RTX_4090.png', 2502000, 'image/png', '/media/NVIDIA_GeForce_RTX_4090.png', '{}'),
                        ('AMD_Radeon_RX_7900_XTX.png', 87000, 'image/png', '/media/AMD_Radeon_RX_7900_XTX.png', '{}'),
                        ('ASUS_ROG_Strix_G16.png', 206000, 'image/png', '/media/ASUS_ROG_Strix_G16.png', '{}'),
                        ('MSI_Raider_GE78_HX.png', 179000, 'image/png', '/media/MSI_Raider_GE78_HX.png', '{}'),
                        ('Apple_MacBook_Air_M2.png', 96000, 'image/png', '/media/Apple_MacBook_Air_M2.png', '{}'),
                        ('Dell_XPS_13.png', 21000, 'image/png', '/media/Dell_XPS_13.png', '{}'),
                        ('Samsung_QN90C_Neo_QLED.png', 54000, 'image/png', '/media/Samsung_QN90C_Neo_QLED.png', '{}'),
                        ('LG_OLED_C3.png', 251000, 'image/png', '/media/LG_OLED_C3.png', '{}'),
                        ('Intel_Core_i9-13900K.png', 127000, 'image/png', '/media/Intel_Core_i9-13900K.png', '{}'),
                        ('AMD_Ryzen_9_7950X.png', 16000, 'image/png', '/media/AMD_Ryzen_9_7950X.png', '{}'),
                        ('Corsair_Vengeance_32GB_DDR5.png', 26000, 'image/png', '/media/Corsair_Vengeance_32GB_DDR5.png', '{}'),
                        ('G.Skill_Trident_Z5_RGB_32GB.png', 18000, 'image/png', '/media/G.Skill_Trident_Z5_RGB_32GB.png', '{}'),
                        ('ASUS_ROG_Strix_Z790-E.png', 1992000, 'image/png', '/media/ASUS_ROG_Strix_Z790-E.png', '{}'),
                        ('MSI_MEG_X670E_Ace.png', 212000, 'image/png', '/media/MSI_MEG_X670E_Ace.png', '{}'),
                        ('Lian_Li_O11_Dynamic_EVO.png', 851000, 'image/png', '/media/Lian_Li_O11_Dynamic_EVO.png', '{}'),
                        ('NZXT_H7_Flow.png', 48000, 'image/png', '/media/NZXT_H7_Flow.png', '{}'),
                        ('Dell_XPS_Desktop.png', 15000, 'image/png', '/media/Dell_XPS_Desktop.png', '{}'),
                        ('HP_Omen_45L.png', 12000, 'image/png', '/media/HP_Omen_45L.png', '{}');

                    INSERT INTO tags (tagname) VALUES
                        ('Desktop'), ('Mouse'), ('Keyboard'), ('Laptop'), ('Gaming'),
                        ('School'), ('Monitor'), ('Component'), ('Graphics card'),
                        ('Processor'), ('RAM'), ('Motherboard'), ('Cases'), ('White'), ('Black');";

                using (var cmd = new NpgsqlCommand(insertDataInTableQuery, conn))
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

                    string query = @"
                        INSERT INTO products (filename, size, type, path, metadata, transformations)
                        VALUES (@filename, @size, @type, @path, @metadata::jsonb, @transformations::jsonb);";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@filename", fileInfo.Name);
                        cmd.Parameters.AddWithValue("@size", fileInfo.Length);
                        cmd.Parameters.AddWithValue("@type", fileType);
                        cmd.Parameters.AddWithValue("@path", "/media/" + fileInfo.Name);
                        cmd.Parameters.AddWithValue("@metadata", "{}");
                        cmd.Parameters.AddWithValue("@transformations", "{}");

                        cmd.ExecuteNonQuery();
                    }
                }
                conn.Close();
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
