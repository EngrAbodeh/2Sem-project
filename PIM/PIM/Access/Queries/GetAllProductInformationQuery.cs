using Npgsql;
using PIM.Data.Queries;
using PIM.Models;
using PIM.Process.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Access.Queries {
    internal class GetAllProductInformationQuery : QueryBase {
        public GetAllProductInformationQuery(Dictionary<string, object?> parameters) : base(parameters) {
            base.query = "select * FROM AllDetails_view;";
        }
        public override ProductView MapFromReader(NpgsqlDataReader reader) {
            var a = reader.GetColumnSchema();
            int sku = reader.GetInt32(0);
            string name = reader.GetString(1);
            string manufacturer = reader.GetString(2);
            float salesPrice = reader.GetFloat(3);
            float priceExclVAT = reader.GetFloat(4);
            int[] size = new int[]
            {
                reader.GetInt32(5),
                reader.GetInt32(6),
                reader.GetInt32(7)
            };
            float weight = reader.GetFloat(8);
            string color = reader.GetString(9);
            string longDesc = reader.GetString(10);
            string shortDesc = reader.GetString(11);
            string categories = reader.GetString(12);
            DateTime date = reader.GetDateTime(13);
            return new ProductView(sku, name, manufacturer, salesPrice, priceExclVAT, size, weight, color, longDesc, shortDesc,categories, date);
        }
    }
}
