using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMS;
using OMS.DataTypes;

namespace OMS.Access.Access_Interfaces
{
    internal interface IStock_Handler
    {


        /// <summary>
        /// 
        /// </summary>
        /// <param name="new_Product"></param>
        /// <returns></returns>
        public int Create_Product_Database(Product new_Product);







        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_ID"></param>
        /// <returns></returns>
        public Product Fetch_Product_Database(int product_ID);


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Product> Fetch_All_Products_Database();







        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_ID"></param>
        /// <param name="updated_Product"></param>
        /// <returns></returns>
        public int Update_Product_Database(int product_ID, Product updated_Product);







        // Search

        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_name"></param>
        /// <returns></returns>
        public List<Product> Search_forProduct_Name(string product_name);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_minPrice"></param>
        /// <param name="product_maxPrice"></param>
        /// <returns></returns>
        public List<Product> Search_forProduct_Price(double product_minPrice, double product_maxPrice);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_ID"></param>
        /// <param name="soldOn_Date"></param>
        /// <param name="time_period"></param>
        /// <returns></returns>
        public List<Order> Search_forOrders_Product_Date(int product_ID, DateTime soldOn_Date, TimeStamp_Duration time_period);







        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_ID"></param>
        /// <returns></returns>
        public int Delete_Product_Database(int product_ID);



    }
}
