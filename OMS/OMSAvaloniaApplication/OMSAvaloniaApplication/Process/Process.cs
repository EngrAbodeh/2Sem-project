using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMSAvaloniaApplication.Access;

namespace OMSAvaloniaApplication.Process
{
    public class Process
    {

        private static Process process_instance;
        private Access.Access access_instance;
        private Order_Processor order_processor_instance;





        private Process() 
        {
            this.access_instance = Access.Access.GetInstance();
            this.order_processor_instance = Order_Processor.GetInstance();
        }

        public static Process GetInstance()
        {
            if (process_instance == null)
            {
                process_instance = new Process();
            }
            return process_instance;
        }





    }
}
