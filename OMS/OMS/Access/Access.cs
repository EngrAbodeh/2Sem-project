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
            return 
        }


        public int Delete_Order_Database(int order_ID)
        {
            return
        }


        public List<Order> Search_forOrder_CustomerID(int customer_ID)
        {
            return
        }


        public List<Order> Search_forOrder_ProductID(int product_ID)
        {
            return
        }


        public List<Order> Search_forOrder_Email(string email)
        {
            return
        }


        public List<Order> Search_forOrder_Date(DateTime created_on)
        {
            return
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
            return
        }


        public int Update_Customer_Database(int customer_ID, Customer updated_Customer)
        {
            return
        }


        public int Delete_Customer_Database(int customer_ID)
        {
            return
        }


        public List<Customer> Search_forCustomer_OrderID(int order_ID)
        {
            return
        }


        public List<Customer> Search_forCustomer_ProductID(int product_ID)
        {
            return
        }


        public List<Customer> Search_forCustomer_Email(string email)
        {
            return
        }


        public List<Customer> Search_forCustomer_Name(string name)
        {
            return
        }







        // Affiliation 

        public int Create_Affiliation_Database(Affiliation new_Affiliation)
        {
            return
        }


        public Affiliation Fetch_Affiliation_Database(int affiliation_ID)
        {
            return
        }


        public List<Affiliation> Fetch_All_Affiliation_Database()
        {
            return
        }


        public int Update_Affiliation_Database(int affiliation_ID, Affiliation updated_Customer)
        {
            return
        }


        public int Delete_Affiliation_Database(int affiliation_ID)
        {
            return
        }











        // ShippingOptions

        public int Create_ShippingOption_Database(Shipping_Option new_ShippingOption)
        {
            return
        }


        public Shipping_Option Fetch_ShippingOption_Database(int shippingOption_ID)
        {
            return
        }


        public List<Shipping_Option> Fetch_All_ShippingOptions_Database()
        {
            return
        }


        public int Update_ShippingOption_Database(int shippingOption_ID, Shipping_Option updated_ShippingOption)
        {
            return
        }


        public int Delete_ShippingOption_Database(int shippingOption_ID)
        {
            return
        }








        // Stock 

        public int Create_Product_Database(Product new_Product)
        {
            return stock_handler.Create_Product_Database(new_Product);
        }


        public Product Fetch_Product_Database(int product_ID)
        {
            return stock_handler.Fetch_Product_Database(product_ID);
        }


        public List<Product> Fetch_All_Products_Database()
        {
            return stock_handler.Fetch_All_Products_Database();
        }



        public int Update_Product_Database(int product_ID, Product updated_Product)
        {
            return stock_handler.Update_Product_Database(product_ID, updated_Product);
        }


        public List<Product> Search_forProduct_Name(string product_name)
        {
            return stock_handler.Search_forProduct_Name(product_name);
        }


        public List<Product> Search_forProduct_Price(double product_minPrice, double product_maxPrice)
        {
            return stock_handler.Search_forProduct_Price(product_minPrice, product_maxPrice);
        }


        public List<Order> Search_forOrders_Product_Date(int product_ID, DateTime soldOn_Date, TimeStamp_Duration time_period)
        {
            return stock_handler.Search_forOrders_Product_Date(product_ID, soldOn_Date, time_period);
        }


        public int Delete_Product_Database(int product_ID)
        {
            return stock_handler.Delete_Product_Database(product_ID);
        }






    }
}