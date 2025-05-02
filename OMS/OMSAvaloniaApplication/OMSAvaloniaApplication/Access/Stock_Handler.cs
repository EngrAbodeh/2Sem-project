using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Access
{
    public class Stock_Handler
    {
        private static Stock_Handler stock_handler_instance;

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        private string connString;

        private Stock_Handler()
        {
        }


        public static Stock_Handler GetInstance()
        {
            if (stock_handler_instance == null)
            {
                stock_handler_instance = new Stock_Handler();
            }
            return stock_handler_instance;
        }

    }
}
