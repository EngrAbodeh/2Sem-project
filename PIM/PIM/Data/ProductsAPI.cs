using Npgsql;
using PIM.Data.Queries;
using PIM.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data;
public static class ProductsAPI
{
    static DatabaseConnection? connection; // The one and only connection needed for operating entire PIM

    public static DatabaseConnection? GetConnection()
    {
        return connection;
    }
    public static void SetConnection(DatabaseConnection connection) // Has to be called before use (With a started connection)
    {
        ProductsAPI.connection = connection;
    }

    // Method for finding products, with the added functionalities:
    // Filtering: Will filter out any products, that arent in the category 'filterTerm'
    // ('filterTerm' should be assigned either null or the name of a category)
    // Searching: Will only return results whose 'name' attribute includes 'searchTerm'
    // (Searching follows the (PG)SQL format LIKE '%' || searchTerm || '%'
    public static async Task<List<ProductDisplay>> FindProducts(string? filterTerm = null, string? searchTerm = null, string? sortBy = null, string? sortOrder = null)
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
        Dictionary<string, object?> param = new Dictionary<string, object?>()
        {
            { "@filterTerm", filterTerm ?? (object)DBNull.Value },
            { "@searchTerm", searchTerm ?? (object)DBNull.Value },
            { "@sortBy", sortBy ?? (object)DBNull.Value },
            { "@sortOrder", sortOrder ?? (object)DBNull.Value }

        };
            FindProductsQuery query = new FindProductsQuery(param); // Creating the query with the relevant paramaters

            List<ProductDisplay> results = await connection.ExecuteQueryAsync<ProductDisplay>(query); // Executing the query via (DatabaseConnection) connection

            return results;
            
            
    }

    public static async Task<List<ProductDisplay>> DeleteProductById(int sku)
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

    
    public static async Task<ProductFull> GetProduct(int sku)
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
        param.Add("@sku", sku);
       
        FindProductQuery query = new FindProductQuery(param); // Creating the query with the relevant paramaters

       List<ProductFull> results = await connection.ExecuteQueryAsync<ProductFull>(query); // Executing the query via (DatabaseConnection) connection

       

        return results[0];
        
    }
}
