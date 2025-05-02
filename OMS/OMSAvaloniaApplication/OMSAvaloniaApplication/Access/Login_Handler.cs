using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Access
{
    public class Login_Handler
    {
        private static Login_Handler login_handler_instance;

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        private string connString;

        private Login_Handler()
        {
        }


        public static Login_Handler GetInstance()
        {
            if (login_handler_instance == null)
            {
                login_handler_instance = new Login_Handler();
            }
            return login_handler_instance;
        }

    }
}
