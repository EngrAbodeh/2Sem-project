using OMS.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.Process.Process_Interfaces
{
    internal interface IOrder_Processes
    {

        // Create

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customer_info"></param>
        /// <param name="item_List"></param>
        /// <param name="shipping_info"></param>
        /// <returns></returns>
        public int Create_Order(Customer customer_info, List<Item> item_List, Shipping shipping_info);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="customer_info"></param>
        /// <param name="item_List"></param>
        /// <param name="shipping_info"></param>
        /// <param name="shipping_address"></param>
        /// <returns></returns>
        public int Create_Order(Customer customer_info, List<Item> item_List, Shipping shipping_info, Address shipping_address);










        // Get

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <returns></returns>
        public Order Get_Order_Info(int order_id);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <returns></returns>
        public string Get_Order_Info_Str(int order_id);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <returns></returns>
        public List<string> Get_Order_Info_StrList(int order_id);





        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <returns></returns>
        public Address Get_Order_ShippingAddress(int order_id);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <returns></returns>
        public string Get_Order_ShippingAddress_Str(int order_id);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <returns></returns>
        public List<string> Get_Order_ShippingAddress_StrList(int order_id);







        // Update 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <param name="shipping_address"></param>
        /// <returns></returns>
        public bool Update_Order_Address(int order_id, Address shipping_address);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public bool Update_Order_Status(int order_id, OrderStatus status);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <param name="new_procent_discount"></param>
        /// <returns></returns>
        public bool Update_Order_Procent_Discount(int order_id, double new_procent_discount);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <param name="new_flat_discount"></param>
        /// <returns></returns>
        public bool Update_Order_Flat_Discount(int order_id, double new_flat_discount);




        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <param name="addTo_procent_discount"></param>
        /// <returns></returns>
        public bool Add_Order_Procent_Discount(int order_id, double addTo_procent_discount);
        

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <param name="addTo_flat_discount"></param>
        /// <returns></returns>
        public bool Add_Order_Flat_Discount(int order_id, double addTo_flat_discount);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <param name="add_Item_to_ItemList"></param>
        /// <returns></returns>
        public bool Add_Order_Item(int order_id, Item add_Item_to_ItemList);








        // Search

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customer_ID"></param>
        /// <returns></returns>
        public List<Order> Search_forOrder_CustomerID(int customer_ID);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_ID"></param>
        /// <returns></returns>
        public List<Order> Search_forOrder_ProductID(int product_ID);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public List<Order> Search_forOrder_Email(string email);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="created_on"></param>
        /// <returns></returns>
        public List<Order> Search_forOrder_Date(DateTime created_on);









        // Delete 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <returns></returns>
        public bool Delete_Order(int order_id);









    }
}
