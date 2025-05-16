using OMS.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.Process.Process_Interfaces
{
    internal interface IStock_Processes
    {






        // Create


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_ID"></param>
        /// <param name="product_name"></param>
        /// <param name="avalible_quantity"></param>
        /// <param name="stock_quantity"></param>
        /// <returns></returns>
        public int Create_Product(int product_ID, string product_name, int avalible_quantity, int stock_quantity);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Generate_SalesReport();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<string> Generate_SalesReport_List();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Dictionary<int, string> Generate_SalesReport_Dict();









        // Get 


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_id"></param>
        /// <returns></returns>
        public Product Get_Product(int product_id);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Product> Get_Product_List();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_id"></param>
        /// <returns></returns>
        public int Get_Product_CurrentlyInstock(int product_id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_id"></param>
        /// <returns></returns>
        public int Get_Product_CurrentlyAvaliable(int product_id);








        // Update 


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_id"></param>
        /// <param name="new_name"></param>
        /// <returns></returns>
        public bool Update_Product_Name(int product_id, string new_name);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_id"></param>
        /// <param name="new_instock"></param>
        /// <returns></returns>
        public bool Update_Product_Instock(int product_id, int new_instock);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_id"></param>
        /// <param name="new_avaliable"></param>
        /// <returns></returns>
        public bool Update_Product_Avaliable(int product_id, int new_avaliable);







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
        public List<Order> Search_forOrders_Product_Date(int product_ID, DateTime soldOn_Date, TimeStamp_Duration time_period = TimeStamp_Duration.Day);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_ID"></param>
        /// <param name="soldOn_Date"></param>
        /// <param name="time_period"></param>
        /// <returns></returns>
        public int Search_forSold_Product_Date(int product_ID, DateTime soldOn_Date, TimeStamp_Duration time_period = TimeStamp_Duration.Day);








        // Delete 


        /// <summary>
        /// 
        /// </summary>
        /// <param name="product_id"></param>
        /// <returns></returns>
        public bool Delete_Product(int product_id);




    }
}
