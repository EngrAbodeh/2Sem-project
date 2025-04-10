using Npgsql;
using PIM.Data.Queries;
using PIM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data {
    internal class AddBulkProductsQuery : QueryBase {
        public AddBulkProductsQuery (Dictionary<string, object?> parameters) : base(parameters) {
            base.query = "INSERT INTO products (name, manufacturer, retail_price, sales_price_vat, height, width, depth, weight, color, long_descr) " +
            "VALUES (@name, @manufacturer, @retail_price, @sales_price_vat, @height, @width, @depth, @weight, @color, @long_descr);";
        }
    }
}
