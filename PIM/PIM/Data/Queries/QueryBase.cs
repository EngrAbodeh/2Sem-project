using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data.Queries;
public abstract class QueryBase
{
    protected string query;
    Dictionary<string, object> parameters;
    protected QueryBase(Dictionary<string, object?> parameters)
    {
        this.parameters = parameters;
    }

    public abstract object MapFromReader(NpgsqlDataReader reader);
    public virtual string GetQuery()
    {
        return query;
    }
    public virtual Dictionary<string, object> GetParamaters()
    {
        return parameters;
    }
}
