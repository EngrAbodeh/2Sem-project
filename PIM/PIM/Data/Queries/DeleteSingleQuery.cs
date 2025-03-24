using System.Collections.Generic;
using Npgsql;

namespace PIM.Data.Queries;

public class DeleteSingleQuery : QueryBase
{
    public DeleteSingleQuery(Dictionary<string, object?> parameters) : base(parameters)
    {
        base.query = "DELETE FROM types WHERE product = @id;DELETE FROM products WHERE sku = @id;";
    }

    public override object MapFromReader(NpgsqlDataReader reader)
    {
        throw new System.NotImplementedException();
    }
}