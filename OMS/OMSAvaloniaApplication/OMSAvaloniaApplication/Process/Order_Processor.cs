using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    internal class Order_Processor
    {

        private static Order_Processor order_processor_instance;
        private OMSAvaloniaApplication.Access.Access access_instance;

        private Order_Data? current_OrderData;





        private Order_Processor()
        {
            this.access_instance = OMSAvaloniaApplication.Access.Access.GetInstance();
        }


        public static Order_Processor GetInstance()
        {
            if (order_processor_instance == null)
            {
                order_processor_instance = new Order_Processor();
            }
            return order_processor_instance;
        }






        private Order_Data create_Order_Data(Customer customer_info, List<Item> item_List) 
        {
            return current_OrderData = new Order_Data(customer_info, item_List);
        }


        private Order_Data create_Order_Data(Customer customer_info, List<Item> item_List, Address shipping_Address)
        {
            return current_OrderData = new Order_Data(customer_info, item_List, shipping_Address);
        }




    }
}
