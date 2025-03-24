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
    static DatabaseConnection? connection;

    public static DatabaseConnection? GetConnection()
    {
        return connection;
    }
    public static void SetConnection(DatabaseConnection connection)
    {
        ProductsAPI.connection = connection;
    }

    public static async Task<List<ProductDisplay>> FindProducts(string? filterTerm, string? searchTerm, string? sortBy, string? sortOrder)
    {
        if (connection == null) 
        {
            throw new Exception("Cannot access method \"FindProducts\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected())
        {
            throw new Exception("Cannot access method \"FindProducts\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }

        Dictionary<string, object?> param = new Dictionary<string, object?>(){
            {"@filterTerm", filterTerm},
            {"@searchTerm", searchTerm },
            {"@sortBy", sortBy},
            {"@sortOrder", sortOrder }
        };

        FindProductsQuery query = new FindProductsQuery(param);

        List<ProductDisplay> results = await connection.ExecuteQueryAsync<ProductDisplay>(query);
        
        return results;

    }

    public static async Task<List<ProductDisplay>> DeleteProductById(int productId)
    {

        if (connection == null) 
        {
            throw new Exception("Cannot access method \"DeleteProductById\" without supplying DatabaseConnection first");
        }
        if (!connection.isConnected())
        {
            throw new Exception("Cannot access method \"DeleteProductById\" without starting DatabaseConnection first \n(Use method StartAsync)");
        }
        
        Dictionary<string, object?> param = new Dictionary<string, object?>(){
            {"@id", productId}
        };

        DeleteSingleQuery query = new DeleteSingleQuery(param);
        
        List<ProductDisplay> results = await connection.ExecuteQueryAsync<ProductDisplay>(query);
        
        return results;
    }
    
}
