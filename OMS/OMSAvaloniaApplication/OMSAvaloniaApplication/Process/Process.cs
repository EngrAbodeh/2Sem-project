using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMSAvaloniaApplication.Access;
using OMSAvaloniaApplication.DataTypes;

namespace OMSAvaloniaApplication.Process
{
    public class Process
    {

        private static Process process_instance;
        private Access.Access access_instance;
        private Order_Processor order_processor;
        private Customer_Processor customer_processor;
        private Stock_Processor stock_processor;
        private Login_Processor login_processor;





        private Process() 
        {
            this.access_instance = Access.Access.GetInstance();
            this.order_processor = new Order_Processor();
            this.customer_processor = new Customer_Processor();
            this.stock_processor = new Stock_Processor();
            this.login_processor = new Login_Processor();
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
