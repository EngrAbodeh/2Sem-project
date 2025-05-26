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
        public Customer Fetch_Customer_Database(int customer_ID);



        /// <summary>
        /// 
        /// </summary>
        /// <param name="customer_ID"></param>
        /// <returns></returns>
        public List<Order> Fetch_CustomerOrders_Database(int customer_ID);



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
        public List<Customer> Search_forCustomer_OrderID(int order_ID);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_ID"></param>
        /// <returns></returns>
        public List<Customer> Search_forCustomer_ProductID(int product_ID);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public List<Customer> Search_forCustomer_Email(string email);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public List<Customer> Search_forCustomer_Name(string name);










        /// <summary>
        /// 
        /// </summary>
        /// <param name="new_Affiliation"></param>
        /// <returns></returns>
        public int Create_Affiliation_Database(Affiliation new_Affiliation);



        /// <summary>
        /// 
        /// </summary>
        /// <param name="affiliation_ID"></param>
        /// <returns></returns>
        public Affiliation Fetch_Affiliation_Database(int affiliation_ID);



        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Affiliation> Fetch_All_Affiliation_Database();



        /// <summary>
        /// 
        /// </summary>
        /// <param name="affiliation_ID"></param>
        /// <param name="updated_Customer"></param>
        /// <returns></returns>
        public int Update_Affiliation_Database(int affiliation_ID, Affiliation updated_Customer);



        /// <summary>
        /// 
        /// </summary>
        /// <param name="affiliation_ID"></param>
        /// <returns></returns>
        public int Delete_Affiliation_Database(int affiliation_ID);





    }
}
