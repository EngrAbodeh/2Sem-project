using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMS;
using OMS.DataTypes;

namespace OMS.Access.Access_Interfaces
{
    internal interface ICustomer_Handler
    {


        /// <summary>
        /// 
        /// </summary>
        /// <param name="new_Customer"></param>
        /// <returns></returns>
        public int Create_Customer_Database(Customer new_Customer);



        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_ID"></param>
        /// <returns></returns>
        public Customer? Fetch_Customer_Database(int customer_ID);



        /// <summary>
        /// 
        /// </summary>
        /// <param name="customer_ID"></param>
        /// <param name="updated_Customer"></param>
        /// <returns></returns>
        public int Update_Customer_Database(int customer_ID, Customer updated_Customer);



        /// <summary>
        /// 
        /// </summary>
        /// <param name="customer_ID"></param>
        /// <returns></returns>
        public int Delete_Customer_Database(int customer_ID);







        // Search

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_ID"></param>
        /// <returns></returns>
        public List<Customer>? Search_forCustomer_OrderID(int order_ID);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_ID"></param>
        /// <returns></returns>
        public List<Customer>? Search_forCustomer_ProductID(int product_ID);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public List<Customer>? Search_forCustomer_Email(string email);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="first_Name"></param>
        /// <param name="last_Name"></param>
        /// <returns></returns>
        public List<Customer>? Search_forCustomer_Name(string first_Name, string last_Name);










        





    }
}
