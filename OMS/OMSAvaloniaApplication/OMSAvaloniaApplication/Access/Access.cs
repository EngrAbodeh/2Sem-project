using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMSAvaloniaApplication.Process;
using OMSAvaloniaApplication.DataTypes;

namespace OMSAvaloniaApplication.Access
{
    public class Access
    {
        private static Access access_instance;
        private Order_Handler order_handler;
        private Customer_Handler customer_handler;
        private Stock_Handler stock_handler;
        private Login_Handler login_handler;

        private readonly string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";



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