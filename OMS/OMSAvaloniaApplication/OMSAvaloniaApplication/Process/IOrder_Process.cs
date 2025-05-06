using OMSAvaloniaApplication.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    internal interface IOrder_Process
    {


        public int Create_Order(Customer customer_info, List<Item> item_List, Shipping shipping_info);

        public int Create_Order(Customer customer_info, List<Item> item_List, Shipping shipping_info, Address shipping_address);


        public int Create_Shipping(Shipping_Option shipping_option, string tracking_number);


        public int Create_Shipping_Options(Delivery_option delivery_option, double shipping_price, string company_name);











    }
}
