using System.Collections.Generic;
using Npgsql;
using PIM.Data.Queries;
using PIM.Models;

namespace PIM.Access.Queries;

internal class GetAllProductsQuery : QueryBase
{
    public GetAllProductsQuery(Dictionary<string, object?> parameters) : base(parameters)
    {
        base.query = "SELECT sku, name, manufacturer, sales_price FROM products";
        //base.query = "SELECT * FROM FindProducts(@filterTerm, @searchTerm, @sortBy, @sortOrder);";
    }

    public override GetAllProducts MapFromReader(NpgsqlDataReader reader)
    {
        var a = reader.GetColumnSchema();
        int sku = reader.GetInt32(0);
        string name = reader.GetString(1);
        string manufacturer = reader.GetString(2);
        float salesPrice = reader.GetFloat(3);
        bool isSelected = false;
        return new GetAllProducts(sku,name, manufacturer, salesPrice, isSelected);
    }
}