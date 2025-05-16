using OMS.DataTypes;
using OMS.Process.Process_Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.Process
{
    internal class Stock_Processor : IStock_Processes
    {
        
        private OMS.Access.Access access_instance;




        public Stock_Processor(OMS.Access.Access access_instance)
        {
            this.access_instance = access_instance;
        }


        

        // Create
        public int Create_Product(int product_ID, string product_name, int avalible_quantity, int stock_quantity)
        {
            try
            {
                // Checking for non-initiate parameter. 
                if (product_ID == null || product_name == null || avalible_quantity == null || stock_quantity == null)
                {
                    throw new ArgumentNullException();
                }


                // .  
                if (product_ID < 0)
                {
                    throw new ArgumentException("Product Id can't be below zero.");
                }
                else if (avalible_quantity < 0)
                {
                    throw new ArgumentException("Avalible quantity can't be below zero.");
                }
                else if (stock_quantity < 0)
                {
                    throw new ArgumentException("Quantity in stock can't be below zero.");
                }


                // Creating temperary object of the "new" order. 
                Product new_Product = new Product(product_ID, product_name, avalible_quantity, stock_quantity);


                // 
                return access_instance.Create_Product_Database(new_Product);
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine(e.Message);
                return -10;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                return -20;
            }
        }




        // Get 
        public Product Get_Product(int product_id)
        {
            try
            {
                // Checking for non-initiate parameter. 
                if (product_id == null)
                {
                    throw new ArgumentNullException();
                }


                // .  
                if (product_id < 0)
                {
                    throw new ArgumentException("Product Id can't be below zero.");
                }


                // Creating temperary object of the "new" order. 
                return access_instance.Fetch_Product_Database(product_id);
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }

        public List<Product> Get_Product_List()
        {
            try
            {
                // Creating temperary object of the "new" order. 
                return access_instance.Fetch_All_Products_Database();
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }

        public int Get_Product_CurrentlyInstock(int product_id)
        {
            try
            {
                // Checking for non-initiate parameter. 
                if (product_id == null)
                {
                    throw new ArgumentNullException();
                }


                // .  
                if (product_id < 0)
                {
                    throw new ArgumentException("Product Id can't be below zero.");
                }

                // Creating temperary object of the "new" order. 
                Product temp_product = access_instance.Fetch_Product_Database(product_id);


                // Creating temperary object of the "new" order. 
                return temp_product.Get_Avaliable_Quantity();
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }

        public int Get_Product_CurrentlyAvaliable(int product_id)
        {
            try
            {
                // Checking for non-initiate parameter. 
                if (product_id == null)
                {
                    throw new ArgumentNullException();
                }


                // .  
                if (product_id < 0)
                {
                    throw new ArgumentException("Product Id can't be below zero.");
                }

                // Creating temperary object of the "new" order. 
                Product temp_product = access_instance.Fetch_Product_Database(product_id);


                // Creating temperary object of the "new" order. 
                return temp_product.Get_Stock_Quantity();
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }





        // Update 
        public bool Update_Product_Name(int product_id, string new_name)
        {
            try
            {
                // Checking for non-initiate parameter. 
                if (product_id == null || new_name == null)
                {
                    throw new ArgumentNullException();
                }


                // .  
                if (product_id < 0)
                {
                    throw new ArgumentException("Product Id can't be below zero.");
                }


                // Creating temperary object of the "new" order. 
                Product updated_product = access_instance.Fetch_Product_Database(product_id);


                // . 
                updated_product.Set_Product_Name(new_name);


                // 
                if (access_instance.Update_Product_Database(updated_product.Get_Product_ID(), updated_product) >= 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }

        public bool Update_Product_Instock(int product_id, int new_instock)
        {
            try
            {
                // Checking for non-initiate parameter. 
                if (product_id == null || new_instock == null)
                {
                    throw new ArgumentNullException();
                }


                // .  
                if (product_id < 0)
                {
                    throw new ArgumentException("Product Id can't be below zero.");
                }


                // Creating temperary object of the "new" order. 
                Product updated_product = access_instance.Fetch_Product_Database(product_id);


                // . 
                updated_product.Set_Stock_Quantity(new_instock);


                // 
                if (access_instance.Update_Product_Database(updated_product.Get_Product_ID(), updated_product) >= 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }

        public bool Update_Product_Avaliable(int product_id, int new_avaliable)
        {
            try
            {
                // Checking for non-initiate parameter. 
                if (product_id == null || new_avaliable == null)
                {
                    throw new ArgumentNullException();
                }


                // .  
                if (product_id < 0)
                {
                    throw new ArgumentException("Product Id can't be below zero.");
                }


                // Creating temperary object of the "new" order. 
                Product updated_product = access_instance.Fetch_Product_Database(product_id);


                // . 
                updated_product.Set_Avaliable_Quantity(new_avaliable);


                // 
                if (access_instance.Update_Product_Database(updated_product.Get_Product_ID(), updated_product) >= 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }





        // Delete 
        public bool Delete_Product(int product_id)
        {
            try
            {
                // Checking for non-initiate parameter. 
                if (product_id == null)
                {
                    throw new ArgumentNullException();
                }


                // .  
                if (product_id < 0)
                {
                    throw new ArgumentException("Product Id can't be below zero.");
                }


                // 
                if (access_instance.Delete_Product_Database(product_id) >= 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }

        
    }



    public enum SalesReport_Duration
    {
        Week,
        Month, 
        Quarter,
        Half_year,
        Year
    }















}
