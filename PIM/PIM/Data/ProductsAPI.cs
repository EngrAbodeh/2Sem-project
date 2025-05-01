using Npgsql;
using NpgsqlTypes;
using PIM.Data.Queries;
using PIM.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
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

    public static async Task<List<ProductDisplay>> AddProductsInBulk(AddBulkData addBulkData, int i) {

        if (connection == null) {
            throw new Exception("Cannot access method \"AddBulkData\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"AddBulkData\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        AddProductsQuery query = new AddProductsQuery(addBulkData.GetProductParameters()[i]);

        List<ProductDisplay> results = await connection.ExecuteQueryAsync<ProductDisplay>(query);

        return results;
    }

    public static async Task<List<ProductDisplay>> AddCategory(string category) {

        if (connection == null) {
            throw new Exception("Cannot access method \"AddCategory\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected()) {
            throw new Exception("Cannot access method \"AddCategory\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>();
        param.Add("@category", category);

        AddCategoriesQuery query = new AddCategoriesQuery(param);

        List<ProductDisplay> results = await connection.ExecuteQueryAsync<ProductDisplay>(query);

        return results;
    }

    public static async Task<List<ProductDisplay>> AddTypes(int product, int category) {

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

        List<ProductDisplay> results = await connection.ExecuteQueryAsync<ProductDisplay>(query);

        return results;
    }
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
}
