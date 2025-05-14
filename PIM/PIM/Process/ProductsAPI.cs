using Npgsql;
using NpgsqlTypes;
using PIM.Access.Queries;
using PIM.Data.Queries;
using PIM.Models;
using PIM.Process.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PIM.Data;
public class ProductsAPI : IProductAPI
{
    private static readonly ProductsAPI productsAPI = new();
    DatabaseConnection? connection; // The one and only connection needed for operating entire PIM

    private ProductsAPI() { }

    public static ProductsAPI GetProductAPI()
    {
        return productsAPI;
    }

    public DatabaseConnection? GetConnection()
    {
        return connection;
    }
    public void SetConnection(DatabaseConnection connection) // Has to be called before use (With a started connection)
    {
        this.connection = connection;
    }

    // Method for finding products, with the added functionalities:
    // Filtering: Will filter out any products, that arent in the category 'filterTerm'
    // ('filterTerm' should be assigned either null or the name of a category)
    // Searching: Will only return results whose 'name' attribute includes 'searchTerm'
    // (Searching follows the (PG)SQL format LIKE '%' || searchTerm || '%'
    public async Task<List<ProductDisplay>> FindProducts(string? filterTerm = null, string? searchTerm = null, string? sortBy = null, string? sortOrder = null)
    {
        if (connection == null) 
        {
            throw new Exception("Cannot access method \"FindProducts\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected())
        {
            throw new Exception("Cannot access method \"FindProducts\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }
        
        // Used for inserting the paramaters into the sql query later
        Dictionary<string, object?> param = new Dictionary<string, object?>(){
        { "@filterTerm", filterTerm ?? (object)DBNull.Value},
        {"@searchTerm", searchTerm ?? (object)DBNull.Value},
        {"@sortBy", sortBy ?? (object)DBNull.Value},
        {"@sortOrder", sortOrder ?? (object)DBNull.Value}
        };

        FindProductsQuery query = new FindProductsQuery(param); // Creating the query with the relevant paramaters

        List<ProductDisplay> results = await connection.ExecuteQueryAsync<ProductDisplay>(query); // Executing the query via (DatabaseConnection) connection
        
        return results;

    }

    public async Task<List<int>> GetAllSku()
    {
        if (connection == null)
        {
            throw new Exception("Cannot access method \"FindProducts\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected())
        {
            throw new Exception("Cannot access method \"FindProducts\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        GetAllSkuQuery query = new GetAllSkuQuery(new Dictionary<string, object?>()); 

        List<int> results = await connection.ExecuteQueryAsync<int>(query); // Executing the query via (DatabaseConnection) connection

        return results;
    }
    public async Task<List<string>> GetAllCategories()
    {
        Dictionary<string, int> raw =  await GetCategories();
        return raw.Keys.ToList();

    }

    internal async Task<List<ProductDisplay>> DeleteProductById(int sku)
    {

        if (connection == null) 
        {
            throw new Exception("Cannot access method \"DeleteProductById\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected())
        {
            throw new Exception("Cannot access method \"DeleteProductById\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>();
            param.Add("@id", sku);

        DeleteSingleQuery query = new DeleteSingleQuery(param);
        
        List<ProductDisplay> results = await connection.ExecuteQueryAsync<ProductDisplay>(query);
        
        return results;
    }

    internal async Task<bool> AddProduct(List<object> allProductParameters) {

        if (connection == null) {
            throw new Exception("Cannot access method \"AddProducts\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"AddProducts\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>();
        param.Add("@name", allProductParameters[0]);
        param.Add("@manufacturer", allProductParameters[1]);
        param.Add("@retail_price", allProductParameters[2]);
        param.Add("@sales_price_vat", allProductParameters[3]);
        param.Add("@height", allProductParameters[4]);
        param.Add("@width", allProductParameters[5]);
        param.Add("@depth", allProductParameters[6]);
        param.Add("@weight", allProductParameters[7]);
        param.Add("@color", allProductParameters[8]);
        param.Add("@long_descr", allProductParameters[9]);
            
        AddProductsQuery query = new AddProductsQuery(param);

        bool results = await connection.ExecuteQueryAsync(query);

        return results;
    }
    internal async Task AddProducts(List<List<object>> allProductParameters) {

        if (connection == null) {
            throw new Exception("Cannot access method \"AddProducts\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"AddProducts\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }
        
        List<AddProductsQuery> queries = new List<AddProductsQuery>();

        foreach (List<object> product in allProductParameters) {
            Dictionary<string, object?> param = new Dictionary<string, object?>();

            param.Add("@name", product[0]);
            param.Add("@manufacturer", product[1]);
            param.Add("@retail_price", product[2]);
            param.Add("@sales_price_vat", product[3]);
            param.Add("@height", product[4]);
            param.Add("@width", product[5]);
            param.Add("@depth", product[6]);
            param.Add("@weight", product[7]);
            param.Add("@color", product[8]);
            param.Add("@long_descr", product[9]);

            queries.Add(new AddProductsQuery(param));
        }

        await connection.ExecuteQueriesAsync(queries);
    }

    internal async Task<bool> AddCategory(string category) {

        if (connection == null) {
            throw new Exception("Cannot access method \"AddCategory\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"AddCategory\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>();
        param.Add("@category", category);

        AddCategoriesQuery query = new AddCategoriesQuery(param);

        bool results = await connection.ExecuteQueryAsync(query);

        return results;
    }

    internal async Task AddCategories(IEnumerable<string> categories) {

        if (connection == null) {
            throw new Exception("Cannot access method \"AddCategory\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"AddCategory\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        List<AddCategoriesQuery> queries = new List<AddCategoriesQuery>();

        foreach (string category in categories) {
            Dictionary<string, object?> param = new Dictionary<string, object?>();

            param.Add("@category", category);

            queries.Add(new AddCategoriesQuery(param));
        }

        await connection.ExecuteQueriesAsync(queries);
    }

    internal async Task AddType(int product, int category) {

        if (connection == null) {
            throw new Exception("Cannot access method \"AddTypes\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"AddTypes\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>();
        param.Add("@product", product);
        param.Add("@category", category);

        AddTypesQuery query = new AddTypesQuery(param);

        await connection.ExecuteQueryAsync(query);
    }
    internal async Task AddTypes(List<(int, int)> links) {

        if (connection == null) {
            throw new Exception("Cannot access method \"AddTypes\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"AddTypes\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        List<AddTypesQuery> queries = new List<AddTypesQuery>();

        foreach((int, int) link in links) {
            Dictionary<string, object?> param = new Dictionary<string, object?>();

            param.Add("@product", link.Item1);
            param.Add("@category", link.Item2);

            queries.Add(new AddTypesQuery(param));
        }

        await connection.ExecuteQueriesAsync(queries);
    }

    public async Task<int> GetLastSKU() {

        if (connection == null) {
            throw new Exception("Cannot access method \"GetLastSKU\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"GetLastSKU\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>();

        GetLastSKUQuery query = new GetLastSKUQuery(param);

        List<int> results = await connection.ExecuteQueryAsync<int>(query);

        return results[0];
    }

    internal async Task<Dictionary<string, int>> GetCategories() {
        if (connection == null) {
            throw new Exception("Cannot access method \"GetCategories\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"GetCategories\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>();

        GetCategoriesQuery query = new GetCategoriesQuery(param);

        List<(string, int)> results = await connection.ExecuteQueryAsync<(string, int)>(query);

        Dictionary<string, int> categories = new Dictionary<string, int>();

        foreach (var result in results) {
            (string category, int id) = result;
            categories.Add(category, id);
        }

        return categories;
    }

    public async Task<ProductFull> GetProduct(int sku)
    {
        if (connection == null)
        {
            throw new Exception("Cannot access method \"FindProducts\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected())
        {
            throw new Exception("Cannot access method \"FindProducts\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>();
        param.Add("@id", sku);

        GetProductBySkuQuery query = new GetProductBySkuQuery(param);

        List<ProductFull> results = await connection.ExecuteQueryAsync<ProductFull>(query);

        return results[0];
    }
    internal async Task<List<ProductView>> GetAllProductInformation() {
        if (connection == null) {
            throw new Exception("Cannot access method \"GetAllProductInformation\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"GetAllProductInformation\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>();

        GetAllProductInformationQuery query = new GetAllProductInformationQuery(param);

        List<ProductView> results = await connection.ExecuteQueryAsync<ProductView>(query);

        return results;
    }
}
