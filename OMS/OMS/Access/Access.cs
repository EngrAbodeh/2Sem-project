using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using OMS.Process;
using OMS.Access.Access_Interfaces;

namespace OMS.Access
{
    // To make sure the right reference to the datatypes are used.
    using OMS.DataTypes;



    /// <summary>
    /// 
    /// </summary>
    public class Access : IOrder_Handler, ICustomer_Handler, IShippingOptions_Handler, IStock_Handler, ILogin_Handler
    {
        // .  
        private static Access access_instance;

        // .  
        private Order_Handler order_handler;
        private Customer_Handler customer_handler;
        private Stock_Handler stock_handler;
        private Login_Handler login_handler;

        // .  
        private readonly string connString;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="connString"></param>
        private Access (string connString)
        {
            this.connString = connString;
            this.customer_handler = new Customer_Handler(this.connString);
            this.order_handler = new Order_Handler(this.connString, ref this.customer_handler);
            this.stock_handler = new Stock_Handler(this.connString);
            this.login_handler = new Login_Handler(this.connString);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="connString"></param>
        /// <returns></returns>
        public static Access GetInstance(string connString)
        {
            if (access_instance == null)
            {
                access_instance = new Access(connString);
            }
            return access_instance;
        }







        // Order

        public int Create_Order_Database(Order new_Order)
        {
            return order_handler.Add_Order_toDatabase(new_Order);
        }


        public Order Fetch_Order_Database(int order_ID)
        {
            return order_handler.GetOrderById(order_ID, reader);
        }


        public int Update_Order_Database(int order_ID, Order updated_Order)
        {

        }


        public int Delete_Order_Database(int order_ID)
        {

        }




        // Customer

        public int Create_Customer_Database(Customer new_Customer)
        {
            return customer_handler.Add_Customer_toDatabase(new_Customer);
        }


        public Customer Fetch_Customer_Database(int customer_ID)
        {
            return customer_handler.GetCustomerById(customer_ID);
        }


        public List<Order> Fetch_CustomerOrders_Database(int customer_ID)
        {

        }


        public int Update_Customer_Database(int customer_ID, Customer updated_Customer)
        {

        }


        public int Delete_Customer_Database(int customer_ID)
        {

        }



        // Affiliation 

        public int Create_Affiliation_Database(Affiliation new_Affiliation)
        {

        }


        public Affiliation Fetch_Affiliation_Database(int affiliation_ID)
        {

        }


        public List<Affiliation> Fetch_All_Affiliation_Database()
        {

        }


        public int Update_Affiliation_Database(int affiliation_ID, Affiliation updated_Customer)
        {

        }


        public int Delete_Affiliation_Database(int affiliation_ID)
        {

        }











        // ShippingOptions

        public int Create_ShippingOption_Database(Shipping_Option new_ShippingOption)
        {

        }


        public Shipping_Option Fetch_ShippingOption_Database(int shippingOption_ID)
        {

        }


        public List<Shipping_Option> Fetch_All_ShippingOptions_Database()
        {

        }


        public int Update_ShippingOption_Database(int shippingOption_ID, Shipping_Option updated_ShippingOption)
        {

        }


        public int Delete_ShippingOption_Database(int shippingOption_ID)
        {

        }








        // Stock 

        public int Create_Product_Database(Product new_Product)
        {

        }


        public Product Fetch_Product_Database(int product_ID)
        {

        }


        public List<Product> Fetch_All_Products_Database()
        {

        }



        public int Update_Product_Database(int product_ID, Product updated_Product)
        {

        }


        public int Delete_Product_Database(int product_ID)
        {

        }






    }
}