using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    /// <summary>
    /// <c> Order : </c> <br/>  
    /// A class that represent a specific order in the OMS system. <br/>  
    /// </summary>
    public class Order : Order_Data, IOrder 
    {
        public int order_ID;
        public int customer_ID;


        public Order(int order_ID, int customer_ID, Customer customer_info, List<Item> item_List) : base( customer_info, item_List)
        {
            this.order_ID = order_ID; 
            this.customer_ID = customer_ID;
        }


        public Order(int order_ID, int customer_ID, Customer customer_info, List<Item> item_List, Address shipping_Address) : base(customer_info, item_List)
        {
            this.order_ID = order_ID;
            this.customer_ID = customer_ID;
        }





    }
    


}

