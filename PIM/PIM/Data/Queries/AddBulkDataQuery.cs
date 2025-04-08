using PIM.Data.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data {
    internal class AddBulkDataQuery : QueryBase {
            public AddBulkDataQuery (Dictionary<string, object?> parameters) : base(parameters) {
                base.query = "INSERT INTO products (name, manufacturer, retail_price, sales_price_vat, height, width, depth, weight, color, long_descr) " +
                "VALUES (@name, @manufacturer, @retail_price, @sales_price_vat, @height, @width, @depth, @weight, @color, @long_descr);";

            }
        }
}
