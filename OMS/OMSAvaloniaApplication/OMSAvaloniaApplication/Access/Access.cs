using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMSAvaloniaApplication.Process;

namespace OMSAvaloniaApplication.Access
{
    public class Access
    {
        private static Access access_instance;
        private Order_Handler order_handler_instance;
        private Customer_Handler customer_handler_instance;
        private Stock_Handler stock_handler_instance;
        private Login_Handler login_handler_instance;

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        private readonly string ConnString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
        private string connString;



        private Access ()
        {

        }


        public static Access GetInstance()
        {
            if (access_instance == null)
            {
                access_instance = new Access();
            }
            return access_instance;
        }


    }
}