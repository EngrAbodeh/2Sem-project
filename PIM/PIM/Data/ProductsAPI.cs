using Npgsql;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data;
    public class ProductsAPI
    {
        DatabaseConnection connection;

        public ProductsAPI(DatabaseConnection connection)
        {
            this.connection = connection;
        }

        public DatabaseConnection GetConnection()
        {
            return connection;
        }


       
    }
