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
        private OMSAvaloniaApplication.Process.Process process_instance;

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        private const string ConnString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
        private string connString;


        private Access ()
        {
            this.process_instance = OMSAvaloniaApplication.Process.Process.GetInstance();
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