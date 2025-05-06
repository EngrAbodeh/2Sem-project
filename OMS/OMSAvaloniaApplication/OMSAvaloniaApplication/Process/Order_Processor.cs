using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMSAvaloniaApplication.DataTypes;

namespace OMSAvaloniaApplication.Process
{
    internal class Order_Processor
    {

        private OMSAvaloniaApplication.Access.Access access_instance;


        private Order_Data? current_OrderData;





        public Order_Processor()
        {
            this.access_instance = OMSAvaloniaApplication.Access.Access.GetInstance();
        }




        public int Create_Order(Customer customer_info, List<Item> item_List, Shipping shipping_info);

        public int Create_Order(Customer customer_info, List<Item> item_List, Shipping shipping_info, Address shipping_address);






        private Order_Data create_Order_Data(Customer customer_info, List<Item> item_List, Shipping shipping_info) 
        {
            return current_OrderData = new Order_Data(customer_info, item_List, shipping_info);
        }


        private Order_Data create_Order_Data(Customer customer_info, List<Item> item_List, Shipping shipping_info, Address shipping_Address)
        {
            return current_OrderData = new Order_Data(customer_info, item_List, shipping_info);
        }




    }
}
