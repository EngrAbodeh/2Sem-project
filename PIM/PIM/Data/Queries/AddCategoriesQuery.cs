using Npgsql;
using PIM.Data.Queries;
using PIM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data {
    internal class AddCategoriesQuery : QueryBase {
        public AddCategoriesQuery(Dictionary<string, object?> parameters) : base(parameters) {
            base.query = "INSERT INTO categories (category) VALUES ('@category');";
        }
    }
}
