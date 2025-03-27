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

    public virtual object MapFromReader(NpgsqlDataReader reader) {
        throw new NotImplementedException();
    }
    public virtual string GetQuery()
    {
        return query;
    }
    public virtual Dictionary<string, object> GetParamaters()
    {
        return parameters;
    }
}
