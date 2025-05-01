using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Controls.Shapes;
using Avalonia.Threading;
using Npgsql;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Interactivity;
using PIM.Data;
using System.Xml;
using Path = System.IO.Path;

namespace PIM;

using Avalonia.Platform.Storage;
using PIM;
using System.IO;
using System.Linq;
using System.Text;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    ProductsAPI productsAPI;
    public MainWindow()
    {
        InitializeComponent();
        UserCredentials.credentials = new UserCredentials(UserCredentials.filePath); // Initialize credentials in constructor
        UserCredentials.ConnectionString =
            $"Host=localhost;Port=5432;Username={UserCredentials.username};Password={UserCredentials.credentials.GetPassword(UserCredentials.username)};Database=postgres";
        productsAPI = ProductsAPI.GetProductAPI();
        DatabaseConnection? connection = new DatabaseConnection(UserCredentials.ConnectionString);
        connection.StartAsync(); // Not awaited, but shouldnt cause problems
        productsAPI.SetConnection(connection);
        MyComboBox.ItemsSource = _availableTags;
    }
    public static async Task<NpgsqlConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(UserCredentials.ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    // Tilf�j bruger knap
    private async void Button_Add_User(object? sender, RoutedEventArgs e)
    {
        string username = Username_Add.Text;
        string password = Password_Add.Text;

        // Tjek om felterne er tomme eller ugyldige
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            outputAdd.Text = "-Username or password can't be\n empty or have whitespaces  \n-Password must be at least 8\n characters long.";
            return;
        }

        string secretCode = SupervisorCode.Text;

        if (secretCode == "Arnes_Store")
        {
            await Authentication.InsertUserAsync(username, password); // Tilf�j brugeren i databasen
            outputAdd.Text = "User added to database: \n" + username;
            Username_Add.Text = "";
            Password_Add.Text = "";
            SupervisorCode.Text = "";
        }
        else
        {
            outputAdd.Text = "WRONG Secret Code";
            SupervisorCode.Text = "";
        }
    }

    // Slet bruger
    private async void Button_Delete_User(object? sender, RoutedEventArgs e)
    {
        var users = await Authentication.GetAllUsersAsync(); // Hent alle brugere
        string username = Username_Delete.Text;

        // Tjek om brugeren findes i databasen
        if (users.Contains(username))
        {
            string secretCode = SupervisorCode_Delete.Text;
            if (secretCode == "Arnes_Store")
            {
                await Authentication.DeleteUserAsync(username); // Slet bruger
                outputAdd_Delete.Text = "User Removed From Database: \n" + username;
                Username_Delete.Text = "";
                SupervisorCode_Delete.Text = "";
            }
            else
            {
                outputAdd_Delete.Text = "WRONG Secret Code";
                SupervisorCode_Delete.Text = "";
            }
        }
        else
        {
            outputAdd_Delete.Text = "User does not exist!";
        }
    }

    // Log ind
    private int _timesWrong = 0;
    private async void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        var users = await Authentication.GetAllUsersAsync();
        var passwords = await Authentication.GetAllPasswordsAsync();

        string username = Username_LogIn.Text;
        string password = Password_LogIn.Text;

        // Hvis brugernavn og kodeord matcher, log ind
        if (users.Contains(username) && passwords.Contains(password))
        {
            _timesWrong = 0;

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                outputLogIn.Text = "Logged In Successfully";
                Username_LogIn.Text = "";
                Password_LogIn.Text = "";
                Button_LogIn.IsEnabled = false;
                Button_LogOut.IsEnabled = true;
                UserManagement.IsVisible = true;
            });
        }
        else
        {
            _timesWrong++;

            outputLogIn.Text = _timesWrong switch
            {
                1 => "Wrong username or password!\n3 TRIES LEFT!",
                2 => "Wrong username or password!\n2 TRIES LEFT!",
                3 => "Wrong username or password!\n1 TRY LEFT!",
                _ => "You can't log in now,\n contact your supervisor!"
            };

            if (_timesWrong >= 4)
            {
                Button_LogIn.IsEnabled = false;
                Password_LogIn.IsEnabled = false;
                Username_LogIn.IsEnabled = false;
                Supervisor_Code.IsEnabled = true;
                SecretCodeApply.IsEnabled = true;
            }
        }
    }

    // Hvis man har skrevet forkert 3+ gange, kan Arne l�se op med en kode
    private void SecretCode_Click(object? sender, RoutedEventArgs e)
    {
        if (Supervisor_Code.Text == "Arnes_Store")
        {
            // Giver adgang igen
            Button_LogIn.IsEnabled = true;
            Password_LogIn.IsEnabled = true;
            Button_LogOut.IsEnabled = false;
            Username_LogIn.IsEnabled = true;
            Supervisor_Code.IsEnabled = false;
            SecretCodeApply.IsEnabled = false;

            Supervisor_Code.Text = "";
            Username_LogIn.Text = "";
            Password_LogIn.Text = "";
            outputLogIn.Text = "";
            _timesWrong = 0;
        }
        else
        {
            Supervisor_Code.Text = "";
            outputLogIn.Text = "WRONG Secret Code";
        }
    }

    // Log ud
    private void LogOutButton_Click(object? sender, RoutedEventArgs e)
    {
        outputLogIn.Text = "Logged Out Successfully";
        Supervisor_Code.Text = "";
        Username_LogIn.Text = "";
        Password_LogIn.Text = "";
        outputAdd.Text = "";

        UserManagement.IsVisible = false;
        Button_LogOut.IsEnabled = false;
        Button_LogIn.IsEnabled = true;
    }

    // Vis produktinformation - Ramin
    public async void OnShowcaseInformationClick(object sender, RoutedEventArgs e)
    {
        //G�r dem read only
        this.FindControl<TextBox>("TextBoxShowName").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowManufacturer").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowRetailPrice").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowSalesPrice").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowHeight").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowWidth").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowDepth").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowWeight").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowColor").IsReadOnly = true;
        this.FindControl<TextBox>("TextBoxShowLongDescription").IsReadOnly = true;

        var writeProductIdTextBox = this.FindControl<TextBox>("WriteProductIdTextBox");
        var sku = writeProductIdTextBox?.Text?.Trim();
        var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer");

        using var connection = await GetConnectionAsync();

        if (string.IsNullOrWhiteSpace(sku))
        {
            textBoxMessageDisplayer.Text = "ProductId is required";
            return;
        }

        if (int.TryParse(sku, out int productId))
        {
            using var command = new NpgsqlCommand(@"SELECT name, manufacturer, retail_price, sales_price_vat, sales_price,
                        height, width, depth, weight, color, long_descr FROM products WHERE sku = @sku", connection);
            command.Parameters.AddWithValue("@sku", productId);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                this.FindControl<TextBox>("TextBoxShowName").Text = reader.GetString(0);
                this.FindControl<TextBox>("TextBoxShowManufacturer").Text = reader.GetString(1);
                this.FindControl<TextBox>("TextBoxShowRetailPrice").Text = reader.GetDecimal(2).ToString();
                this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text = reader.GetDecimal(3).ToString();
                this.FindControl<TextBox>("TextBoxShowSalesPrice").Text = reader.GetDecimal(4).ToString();
                this.FindControl<TextBox>("TextBoxShowHeight").Text = reader.GetDecimal(5).ToString();
                this.FindControl<TextBox>("TextBoxShowWidth").Text = reader.GetDecimal(6).ToString();
                this.FindControl<TextBox>("TextBoxShowDepth").Text = reader.GetDecimal(7).ToString();
                this.FindControl<TextBox>("TextBoxShowWeight").Text = reader.GetDecimal(8).ToString();
                this.FindControl<TextBox>("TextBoxShowColor").Text = reader.GetString(9);
                this.FindControl<TextBox>("TextBoxShowLongDescription").Text = reader.GetString(10);
            }

            textBoxMessageDisplayer.Text = "Information shown";
        }
        else
        {
            textBoxMessageDisplayer.Text = $"Incorrect input format,\nProductId is a number.";
        }
    }

    // Rediger produktinformation - Ramin
    public async void OnUpdateProductClick(object sender, RoutedEventArgs e)
    {
        var textBoxShowName = this.FindControl<TextBox>("TextBoxShowName");
        var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer");

        if (textBoxShowName.Text == null)
        {
            textBoxMessageDisplayer.Text = $"No information shown yet, \n cannot update product until there is information!";
        }
        else
        {
            textBoxShowName.IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowManufacturer").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowRetailPrice").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowHeight").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowWidth").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowDepth").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowWeight").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowColor").IsReadOnly = false;
            this.FindControl<TextBox>("TextBoxShowLongDescription").IsReadOnly = false;

            textBoxMessageDisplayer.Text = "Product Info is editable";
        }
    }


    private async Task<Dictionary<int, string>> FindProductById(int id) //Uses SKU to find product
    {
        Dictionary<int, string> product = new Dictionary<int, string>();
        
        using var connection = await GetConnectionAsync();
        using var command = new NpgsqlCommand("SELECT * FROM products WHERE sku = (@id)", connection);
        command.Parameters.AddWithValue("@id", id);
        
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            product.Add(reader.GetInt32(0), reader.GetString(1));
        }

        return product;
    }
    
    

    // Evt lave en exception handling til tomme felter i Add product.
    // være sikker på at tags kan blive omdannet til SQL.
    
    public static async Task InsertProductAsync(string name, string manufacturer, float retail_price, float sales_price_vat, float height, float width, float depth, float weight, string color, string long_d, string category)
    {
                using var connection = await GetConnectionAsync();
                using var command = new NpgsqlCommand("INSERT INTO products (name, manufacturer, retail_price, sales_price_vat, height, width, depth, weight, color, long_descr, category) VALUES (@nam, @manu, @ret_price, @sale_price_var, @hei, @wid, @dep, @wei, @col, @long_d, @cat)", connection);
                command.Parameters.AddWithValue("@nam", name);
                command.Parameters.AddWithValue("@manu", manufacturer);
                command.Parameters.AddWithValue("@ret_price", retail_price);
                command.Parameters.AddWithValue("@sale_price_var", sales_price_vat);
                command.Parameters.AddWithValue("@hei", height);
                command.Parameters.AddWithValue("@wid", width);
                command.Parameters.AddWithValue("@dep", depth);
                command.Parameters.AddWithValue("@wei", weight);
                command.Parameters.AddWithValue("@col", color);
                command.Parameters.AddWithValue("@long_d", long_d);
                command.Parameters.AddWithValue("@cat", category);
                await command.ExecuteNonQueryAsync();
    }
    
    public async void Add_Product(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string insert_name = P_name.Text;
        string inser_manu = P_manu.Text;
        float insert_retail_price = float.Parse(P_retprice.Text);
        float insert_sales_price_var = float.Parse(P_saleprice_vat.Text);
        float insert_hei = float.Parse(P_height.Text);
        float insert_wid = float.Parse((P_width.Text));
        float insert_dep = float.Parse(P_depth.Text);
        float insert_wei = float.Parse(P_weight.Text);
        string insert_col = P_color.Text;
        string insert_long_d = P_long_d.Text;
        string insert_cat = SelectedBox.Text;
        await InsertProductAsync(insert_name, inser_manu, insert_retail_price, insert_sales_price_var, insert_hei, insert_wid, insert_dep, insert_wei, insert_col, insert_long_d, insert_cat);
        Results.Text = $"Inserted product: {insert_name}";
    }


    private void ClearHandler(object? sender, RoutedEventArgs e)
    {
        P_name.Text = "";
        P_manu.Text = "";
        P_retprice.Text = "";
        P_saleprice_vat.Text = "";
        P_height.Text = "";
        P_width.Text = "";
        P_depth.Text = "";
        P_weight.Text = "";
        P_color.Text = "";
        P_long_d.Text = "";
    }
    
    private List<string> _availableTags = new()
    {
        "Tag 1", "Tag 2", "Tag 3"
    };
    
    private void MyComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (SelectedBox != null)
        {
            // Split existing values into a list
            var currentValues = string.IsNullOrEmpty(SelectedBox.Text)
                ? new List<string>()
                : SelectedBox.Text
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

            // Get the selected tag from the ComboBox
            if (MyComboBox.SelectedItem is string selected && !currentValues.Contains(selected))
            {
                currentValues.Add(selected);
                SelectedBox.Text = string.Join(", ", currentValues);

                AddTagToAvailableTags(selected);
            }
        }
        else
        {
            Console.WriteLine("SelectedBox is null");
        }

    }

    private async void DelPickerClickHandler(object? sender, RoutedEventArgs e)
    {

        int id;
        try
        {
            id = Int32.Parse(Delid.Text);

            //Finds the chosen product
            Dictionary<int, string> product = await FindProductById(id);

            //Changes GUI visibilities
            Delid.IsVisible = false;
            DelPicker.IsVisible = false;
            DelDesc.IsVisible = true;
            DelProductDisplay.IsVisible = true;
            DelConfirm.IsVisible = true;
            DelCancel.IsVisible = true;

            //Display information to user
            string? productName = product[id];
            DelProductDisplay.Text = productName;
            DelExceptionTextBlock.Text = "";
        }
        catch (FormatException)
        {
            //Choose valid SKU
            DelExceptionTextBlock.Text = "Please enter a valid number";
            DelGUIReset();
        }
        catch (KeyNotFoundException)
        {
            //Product does not exist
            DelExceptionTextBlock.Text = "Unable to find product";
            DelGUIReset();
        }
        catch (Exception)
        {
            //Unknown error
            DelExceptionTextBlock.Text = "Deletion request failed";
            DelGUIReset();
        } 
    }

    private void DelGUIReset()
    {
        Delid.IsVisible = true;
        DelPicker.IsVisible = true;
        DelDesc.IsVisible = false;
        DelProductDisplay.IsVisible = false;
        DelConfirm.IsVisible = false;
        DelCancel.IsVisible = false;
        Delid.Text = "";
    }

    private async void ConfirmDelete(object? sender, RoutedEventArgs e)
    {
        
            Console.WriteLine(Delid.Text);
            await productsAPI.DeleteProductById(Int32.Parse(Delid.Text));        
        DelGUIReset();
    }

    private void CancelDelete(object? sender, RoutedEventArgs e)
    {
        DelGUIReset();
    }

    // Gem redigeret produktinformation - Ramin
    public async void OnSaveProductInformationClick(object sender, RoutedEventArgs e)
    {
        using var connection = await GetConnectionAsync();

        var productId = this.FindControl<TextBox>("WriteProductIdTextBox").Text;
        var name = this.FindControl<TextBox>("TextBoxShowName").Text;
        var manufacturer = this.FindControl<TextBox>("TextBoxShowManufacturer").Text;
        var retailPriceTextBox = this.FindControl<TextBox>("TextBoxShowRetailPrice").Text;
        var salesPriceVATTextBox = this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text;
        var heightTextBox = this.FindControl<TextBox>("TextBoxShowHeight").Text;
        var widthTexbox = this.FindControl<TextBox>("TextBoxShowWidth").Text;
        var depthTextBox = this.FindControl<TextBox>("TextBoxShowDepth").Text;
        var weightTextBox = this.FindControl<TextBox>("TextBoxShowWeight").Text;
        var color = this.FindControl<TextBox>("TextBoxShowColor").Text;
        var longDescription = this.FindControl<TextBox>("TextBoxShowLongDescription").Text;

        int.TryParse(productId, out int sku);
        decimal.TryParse(retailPriceTextBox, out decimal retailPrice);
        decimal.TryParse(salesPriceVATTextBox, out decimal salesPriceVAT);
        int.TryParse(heightTextBox, out int height);
        int.TryParse(widthTexbox, out int width);
        int.TryParse(depthTextBox, out int depth);
        decimal.TryParse(weightTextBox, out decimal weight);

        using var command = new NpgsqlCommand(@"UPDATE products 
            SET name = @name, manufacturer = @manufacturer, retail_price = @retailPrice,
                sales_price_vat = @salesPriceVAT, height = @height, width = @width, depth = @depth,
                weight = @weight, color = @color, long_descr = @longDescription
            WHERE sku = @sku", connection);

        command.Parameters.AddWithValue("@sku", sku);
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@manufacturer", manufacturer);
        command.Parameters.AddWithValue("@retailPrice", retailPrice);
        command.Parameters.AddWithValue("@salesPriceVAT", salesPriceVAT);
        command.Parameters.AddWithValue("@height", height);
        command.Parameters.AddWithValue("@width", width);
        command.Parameters.AddWithValue("@depth", depth);
        command.Parameters.AddWithValue("@weight", weight);
        command.Parameters.AddWithValue("@color", color);
        command.Parameters.AddWithValue("@longDescription", longDescription);

        await command.ExecuteNonQueryAsync();

        this.FindControl<TextBox>("TextBoxShowName").Text = null;
        this.FindControl<TextBox>("TextBoxShowManufacturer").Text = null;
        this.FindControl<TextBox>("TextBoxShowRetailPrice").Text = null;
        this.FindControl<TextBox>("TextBoxShowSalesPriceVAT").Text = null;
        this.FindControl<TextBox>("TextBoxShowSalesPrice").Text = null;
        this.FindControl<TextBox>("TextBoxShowHeight").Text = null;
        this.FindControl<TextBox>("TextBoxShowWidth").Text = null;
        this.FindControl<TextBox>("TextBoxShowDepth").Text = null;
        this.FindControl<TextBox>("TextBoxShowWeight").Text = null;
        this.FindControl<TextBox>("TextBoxShowColor").Text = null;
        this.FindControl<TextBox>("TextBoxShowLongDescription").Text = null;

        var textBoxMessageDisplayer = this.FindControl<TextBox>("TextBoxMessageDisplayer");
        textBoxMessageDisplayer.Text = $"Product:{productId} is updated.";
    }

    //Add bulk data -----------------------------------------------------------------------------------------------------------
    private async Task<int> GetLastProductSKU() {
        //Finds the sku for the last product, when i know that i can easily calculate the sku for new products that gets added.
        //This is needed when i have to add the connection between the product and its categories in the types table.
        //The value has to be returned by AddProducts(), otherwise it doesn't work, i'm not sure why.

        using var connection = await GetConnectionAsync();

        int lastProductSKU = 0;

        using var command = new NpgsqlCommand("SELECT sku FROM products ORDER BY sku DESC LIMIT 1;", connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync()) {
            lastProductSKU = reader.GetInt32(0);
        }
        return lastProductSKU;
    }//used in AddProducts
    private async Task<(Dictionary<string, int>, List<string>)> GetCategories(AddBulkData addBulkData) {
        //Makes a dictionary of all the category in the database (including the new categories), the key is the category and the id. Used when adding to the types table.
        //The value has to be returned by AddCategory(), otherwise it doesn't work, i'm not sure why.

        //It also makes a list of the items that has to be added to the database. Used in AddCategory() to add the categories to the database :D

        Dictionary<string, int> categories = new Dictionary<string, int>();
        List<string> newCategories = new List<string>();

        using var connection = await GetConnectionAsync();
        using var command = new NpgsqlCommand("SELECT * FROM categories", connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync()) {
            categories.Add(reader.GetString(1), reader.GetInt32(0));
        }

        HashSet<string> AllCategories = addBulkData.GetAllCategories();
        
        foreach (string category in AllCategories) {
            bool containsCategory = categories.ContainsKey(category);
            if (containsCategory == false) {
                categories.Add(category, categories.Count + 1);
                newCategories.Add(category);
            }
        }
        return (categories, newCategories);
    }//used in AddCategory
    private async Task<int> AddProducts(AddBulkData addBulkData) {
        //Adds all the new products to the database and return the sku of the first one

        int productSKU = await GetLastProductSKU() +1;

        int productAmount = addBulkData.GetAmountOfProducts();

        DatabaseConnection? connection = new DatabaseConnection(UserCredentials.ConnectionString);
        await connection.StartAsync();
        ProductsAPI.SetConnection(connection);

        for (int i = 0; i < productAmount; i++) {
            await ProductsAPI.AddProductsInBulk(addBulkData, i);
        }
        connection.StopAsync();

        return productSKU;
    }
    private async Task<Dictionary<string, int>> AddCategory(AddBulkData addBulkData) {
        //Adds all the new categories to the database and return all the categories and there id

        (Dictionary<string, int> categories, List<string> newCategories) = await GetCategories(addBulkData);

        DatabaseConnection? connection = new DatabaseConnection(UserCredentials.ConnectionString);
        await connection.StartAsync();
        ProductsAPI.SetConnection(connection);

        for (int i = 0; i < newCategories.Count; i++) {
            await ProductsAPI.AddCategory(newCategories[i]);
        }

        connection.StopAsync();

        return categories;
    }
    public async void AddBulkDataConfirm_Click(object sender, RoutedEventArgs e) {
        string? filepath = null;

        //Reads the path
        using (StreamReader sr = new StreamReader("filepath.txt")) {
            filepath = sr.ReadLine();
        }
        File.Delete("filepath.txt");

        AddBulkData addBulkData = new AddBulkData(filepath);

        if (addBulkData.GetAllInformationAvalible()) {
            int productSKU = await AddProducts(addBulkData);//Both adds the new products and returns productSKU
            Dictionary<string, int> categoriesInDatebase = await AddCategory(addBulkData);//Both adds the new categories and returns all categories and there id from the data base
            List<List<string>> categories = addBulkData.GetCategoriesSortedByProduct();
            int productAmount = addBulkData.GetAmountOfProducts();

            //Add types
            DatabaseConnection? connection = new DatabaseConnection(UserCredentials.ConnectionString);
            await connection.StartAsync();
            ProductsAPI.SetConnection(connection);

            for (int i = 0; i < productAmount; i++) {
                for (int j = 0; j < categories[i].Count; j++) {
                    await ProductsAPI.AddTypes(productSKU, categoriesInDatebase[categories[i][j]]);
                    //i is the product number, so 0 would be the first product from the document
                    //j is the category number for that specific product
                    //categories[2][0] would be "Monitor" for NewProducts.csv, because that is category number 0 for product number 2
                }
                productSKU++;
            }
            await connection.StopAsync();

            displayInformation.Text = $"{productAmount} products were added";
            AddBulkDataConfirm.IsEnabled = false;
        }
        else {
            string mistakesInFile = string.Join("\n", addBulkData.GetMistakesInFile());
            displayInformation.Text = $"No products were added, fix the mistakes in your file:\n{mistakesInFile}";
        }
    }
    private void ClearTags_Click(object? sender, RoutedEventArgs e)
    {
        SelectedBox.Text = "";
    }

    private void NewCategory(object? sender, RoutedEventArgs e)
    {
        string newTag = NewTagTextBox.Text;

        if (!string.IsNullOrEmpty(newTag) && !_availableTags.Contains(newTag))
        {
            _availableTags.Add(newTag); 
            // Clear the existing binding
            MyComboBox.ItemsSource = null;
            MyComboBox.ItemsSource = _availableTags; // Rebind the updated list
        }
        NewTagConfirm.Text = $"Created tag: {newTag}";
    }

    private async void OpenFileButton_Click(object sender, RoutedEventArgs args) 
    {
        string? localPath = null;

        //I only wan't csv files
        FilePickerFileType csvFileType = new FilePickerFileType("Only CSV files") {
            Patterns = new[] { "*.csv" }
        };

        // Get top level from the current control.
        TopLevel? topLevel = TopLevel.GetTopLevel(this);

        // Start async operation to open the dialog.
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions {
            Title = "Open CSV File",
            AllowMultiple = false,
            FileTypeFilter = new[] { csvFileType }
        });

        if (files.Count == 1) {
            localPath = files[0].TryGetLocalPath();

            if (localPath != null) {
                displayInformation.Text = $"You have selected this file:\n{localPath}\n\nIf this is correct press confirm.";

                //Make sure no path exist
                if (File.Exists("filepath.txt")) {
                    File.Delete("filepath.txt");
                }
                //Create file with the file path
                using (FileStream fs = File.Create("filepath.txt"))
                {
                    byte[] info = new UTF8Encoding(true).GetBytes(localPath);
                    // Add some filepath to the file.
                    fs.Write(info, 0, info.Length);
                }
             
                //Create file with the file path
                using (FileStream fs = File.Create("filepath.txt"))
                {
                    byte[] info = new UTF8Encoding(true).GetBytes(localPath);
                    // Add some filepath to the file.
                    fs.Write(info, 0, info.Length);
                }
                AddBulkDataConfirm.IsEnabled = true;
            }
        }
    }
    private void AddTagToAvailableTags(string newTag)
    {
        // Add the new tag to _availableTags if it's not already present
        if (!_availableTags.Contains(newTag))
        {
            _availableTags.Add(newTag);
            // Rebind the ComboBox to the updated _availableTags list
            MyComboBox.ItemsSource = null; // Clear existing binding
            MyComboBox.ItemsSource = _availableTags; // Rebind the updated list
        }
    }
}


