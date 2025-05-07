using OMSAvaloniaApplication.Process.Process_Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    internal class Login_Processor : ILogin_Processes
    {

        private OMSAvaloniaApplication.Access.Access access_instance;




        public Login_Processor()
        {
            this.access_instance = OMSAvaloniaApplication.Access.Access.GetInstance();
        }




    }
}
