using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data.Queries {
    internal class AddTypesQuery : QueryBase {
        public AddTypesQuery(Dictionary<string, object?> parameters) : base(parameters) {
            base.query = "INSERT INTO types (product, category) VALUES (@product, @category);";
        }
    }
}
