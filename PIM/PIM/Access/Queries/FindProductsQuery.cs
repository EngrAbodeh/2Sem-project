using Npgsql;
using PIM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data.Queries
{
    internal class FindProductsQuery : QueryBase
    {
        public FindProductsQuery(Dictionary<string, object?> parameters) : base(parameters)
        {
            //base.query = "SELECT * FROM products;";
            base.query = "SELECT * FROM FindProducts(@filterTerm, @searchTerm, @sortBy, @sortOrder);";
        }

        public override ProductDisplay MapFromReader(NpgsqlDataReader reader)
        {
            int sku = reader.GetInt32(0);
            string name = reader.GetString(1);
            float priceInclVAT = reader.GetFloat(2);
            int[] size = new int[]
            {
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.GetInt32(5)
            };
            float weight = reader.GetFloat(6);
            string color = reader.GetString(7);
            string shortDesc = reader.GetString(8);

            return new ProductDisplay(sku,
                                   name,
                                   priceInclVAT,
                                   size,
                                   weight,
                                   color,
                                   shortDesc
                                   );
        }
    }
}
