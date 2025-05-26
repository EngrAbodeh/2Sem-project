using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using OMS.Access.Access_Interfaces;
using OMS.DataTypes;

namespace OMS.Access
{
    public class Stock_Handler : IStock_Handler
    {


        private readonly string connString;

        public Stock_Handler(string connString)
        {
            this.connString = connString;

        }









        // Under construction. ;) 
        public int Create_Product_Database(Product new_Product)
        {
            try
            {
                // https://chatgpt.com/share/682a03b9-3ef8-8004-b224-644074ceb452 


                // Create and connect to the database, using the "connString". 
                using var conn = new NpgsqlConnection(connString);
                conn.Open();

                int? result;

                // Creates the Quary to be send/executed by the database. 
                // "RETURNING order_id" returns the ID.
                using (NpgsqlCommand cmd = new NpgsqlCommand(@"
                INSERT INTO product (product_id, name, price, stock_quantity, avaliable_quantity)
                VALUES (@product_id_value, @name_value, @price_value, @stock_quantity_value, @avaliable_quantity_value)
                ON CONFLICT (product_id) DO NOTHING
                RETURNING id", conn) )
                {
                    // Fills up the quary with the data needed. 
                    cmd.Parameters.AddWithValue("product_id_value", new_Product.Get_Product_ID());
                    cmd.Parameters.AddWithValue("name_value", new_Product.Get_Name());
                    cmd.Parameters.AddWithValue("price_value", 0);
                    cmd.Parameters.AddWithValue("stock_quantity_value", new_Product.Get_Stock_Quantity());
                    cmd.Parameters.AddWithValue("avaliable_quantity_value", new_Product.Get_Avaliable_Quantity());

                    // Sends/executer the quary and returns an int value (the ID). 
                    result = cmd.ExecuteNonQuery();


                    if (result != null)
                    {
                        int insertedId = (int)result;
                        Console.WriteLine($"Inserted user with ID: {insertedId}");
                    }
                    else
                    {
                        Console.WriteLine("No row inserted due to conflict.");
                    }
                }



                return result;

            }
            catch (PostgresException ex) when (ex.SqlState == "23505") // Unique violation
            {
                Console.WriteLine("Error: Violation of unique constraint.");
                return -1;
            }
            catch (PostgresException ex) when (ex.SqlState == "23503") // Foreign key violation
            {
                Console.WriteLine("Error: Foreign key constraint violation.");
                return -1;
            }
            catch (PostgresException ex) when (ex.SqlState == "23502") // Not null violation
            {
                Console.WriteLine("Error: Not null constraint violation.");
                return -1;
            }
        }







        public Product Fetch_Product_Database(int product_ID)
        {
            return
        }



        public List<Product> Fetch_All_Products_Database()
        {
            return
        }







        public int Update_Product_Database(int product_ID, Product updated_Product)
        {
            return
        }







        // Search

        public List<Product> Search_forProduct_Name(string product_name)
        {
            return
        }



        public List<Product> Search_forProduct_Price(double product_minPrice, double product_maxPrice)
        {
            return
        }



        public List<Order> Search_forOrders_Product_Date(int product_ID, DateTime soldOn_Date, TimeStamp_Duration time_period)
        {
            return
        }







        public int Delete_Product_Database(int product_ID)
        {
            return
        }









    }
}
