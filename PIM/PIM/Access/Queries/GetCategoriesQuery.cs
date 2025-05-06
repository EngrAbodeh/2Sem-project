using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data.Queries {
    internal class GetCategoriesQuery : QueryBase {
        public GetCategoriesQuery(Dictionary<string, object?> parameters) : base(parameters) {
            base.query = "SELECT * FROM categories";
        }
        public override object MapFromReader(NpgsqlDataReader reader) {

            return (reader.GetString(1), reader.GetInt32(0));
        }
    }
}
