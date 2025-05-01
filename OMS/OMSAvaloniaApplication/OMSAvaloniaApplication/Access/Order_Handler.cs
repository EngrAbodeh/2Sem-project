using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMSAvaloniaApplication.Process;

namespace OMSAvaloniaApplication.Access
{
    public class Order_Handler
    {
        private static Order_Handler order_handler_instance;
        private Customer_Handler customer_handler_instance;
        private Access access_instance;

        private string host;
        private int port;
        private string database;
        private string username;
        private string password;
        private string connString;

        private Order_Handler()
        {
            this.access_instance = Access.GetInstance();
            this.customer_handler_instance = Customer_Handler.GetInstance();
        }


        public static Order_Handler GetInstance()
        {
            if (order_handler_instance == null)
            {
                order_handler_instance = new Order_Handler();
            }
            return order_handler_instance;
        }



        public int Add_Order_toDatabase (Order new_order)
        {
            // calls all the insert method to create an new order in the database. 
            int temp_order_ID;

            // Step 1. insert ZIP.
            // Step 2. insert customer.
            customer_handler_instance.Add_Customer_toDatabase( new_order.Get_customer_info() );

            // Step 3. insert shipping options.
            InsertShippingOption( , );

            // Step 4. insert order.
            temp_order_ID = InsertOrder( , , , , , , );

            // Step 5. insert supplier.
            InsertSupplier( );

            // Step 6. insert product.
            InsertProduct( , , , , , );

            // Step 7. insert item list.
            InsertItemList( , , , );

            // Step 8. insert Shipping.
            InsertShipping( , , , , , );

            return temp_order_ID;
        }



        private int InsertOrder(string status, DateTime created_on, decimal total, string shipping_address, decimal delivery_fee, int shipping_option_id, int customer_id)
        {
            // Create and connect to the database, using the "connString". 
            const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Creates the Quary to be send/executed by the database. 
            // "RETURNING order_id" returns the ID.
            using var cmd = new NpgsqlCommand(@"
            INSERT INTO orders (shipping_option_id, delivery_fee, status, created_on, total, shipping_address, customer_id)
            VALUES (@shipping_option_id, @delivery_fee, @status, @created_on, @total, @shipping_address, @customer_id)
            RETURNING order_id", conn);

            // Fills up the quary with the data needed. 
            cmd.Parameters.AddWithValue("shipping_option_id", shipping_option_id);
            cmd.Parameters.AddWithValue("delivery_fee", delivery_fee);
            cmd.Parameters.AddWithValue("status", status);
            cmd.Parameters.AddWithValue("created_on", created_on);
            cmd.Parameters.AddWithValue("total", total);
            cmd.Parameters.AddWithValue("shipping_address", shipping_address);
            cmd.Parameters.AddWithValue("customer_id", customer_id);

            // Sends/executer the quary and returns an int value (the ID). 
            return (int)cmd.ExecuteScalar();
            
            //conn.Close();
        }


        private int InsertProduct(string product_name, string category, string description, decimal price, int stock_quantity, int supplier_id)
        {
            // Create and connect to the database, using the "connString". 
            const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Creates the Quary to be send/executed by the database. 
            // "RETURNING order_id" returns the ID.
            using var cmd = new NpgsqlCommand(@"
            INSERT INTO product (name, category, description, price, stock_quantity, supplier_id) 
            VALUES (@name, @category, @description, @price, @stock_quantity, @supplier_id) 
            RETURNING product_id", conn);

            // Fills up the quary with the data needed. 
            cmd.Parameters.AddWithValue("name", product_name);
            cmd.Parameters.AddWithValue("category", category);
            cmd.Parameters.AddWithValue("description", description);
            cmd.Parameters.AddWithValue("price", price);
            cmd.Parameters.AddWithValue("stock_quantity", stock_quantity);
            cmd.Parameters.AddWithValue("supplier_id", supplier_id);

            // Sends/executer the quary and returns an int value (the ID). 
            return (int)cmd.ExecuteScalar();

            //conn.Close();
        }

        public int InsertItemList(int order_id, int product_id, int quantity, decimal price_per_unit)
        {
            // Create and connect to the database, using the "connString". 
            const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Creates the Quary to be send/executed by the database. 
            // "RETURNING order_id" returns the ID.
            using var cmd = new NpgsqlCommand(@"
            INSERT INTO item_list (order_id, product_id, quantity, price_per_unit) 
            VALUES (@order_id, @product_id, @quantity, @price_per_unit) 
            RETURNING item_id", conn);

            // Fills up the quary with the data needed. 
            cmd.Parameters.AddWithValue("order_id", order_id);
            cmd.Parameters.AddWithValue("product_id", product_id);
            cmd.Parameters.AddWithValue("quantity", quantity);
            cmd.Parameters.AddWithValue("price_per_unit", price_per_unit);

            // Sends/executer the quary and returns an int value (the ID). 
            return (int)cmd.ExecuteScalar();

        }


        private int InsertShipping(int order_id, string shipping_method, string tracking_number, DateTime shipped_on, DateTime estimated_delivery, string shipping_status)
        {
            // Create and connect to the database, using the "connString". 
            const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Creates the Quary to be send/executed by the database. 
            // "RETURNING order_id" returns the ID.
            using var cmd = new NpgsqlCommand(@"
            INSERT INTO shipping (order_id, shipping_method, tracking_number, shipped_on, estimated_delivery, status) 
            VALUES (@order_id, @shipping_method, @tracking_number, @shipped_on, @estimated_delivery, @status) 
            ON CONFLICT (tracking_number) DO NOTHING
            RETURNING shipping_id", conn);

            // Fills up the quary with the data needed. 
            cmd.Parameters.AddWithValue("order_id", order_id);
            cmd.Parameters.AddWithValue("shipping_method", shipping_method);
            cmd.Parameters.AddWithValue("tracking_number", tracking_number);
            cmd.Parameters.AddWithValue("shipped_on", shipped_on);
            cmd.Parameters.AddWithValue("estimated_delivery", estimated_delivery);
            cmd.Parameters.AddWithValue("status", shipping_status);

            // Sends/executer the quary and returns an int value (the ID). 
            var result = cmd.ExecuteScalar();

            // Check if still works?
            if (result != null)
            {
                return (int)result;
            }

            // Creates the Quary to be send/executed by the database. 
            using var fetchCmd = new NpgsqlCommand("SELECT shipping_id FROM shipping WHERE tracking_number = @tracking_number", conn);

            // Fills up the quary with the data needed. 
            fetchCmd.Parameters.AddWithValue("tracking_number", tracking_number);

            // Sends/executer the quary and returns an int value (the ID). 
            return (int)fetchCmd.ExecuteScalar();

            //conn.Close();
        }



        private int InsertShippingOption(string delivery_option, decimal delivery_price)
        {
            // Create and connect to the database, using the "connString". 
            const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Creates the Quary to be send/executed by the database. 
            // "RETURNING order_id" returns the ID.
            using var cmd = new NpgsqlCommand(@"
            INSERT INTO shipping_options (delivery_option, price) 
            VALUES (@delivery_option, @price) RETURNING id", conn);

            // Fills up the quary with the data needed. 
            cmd.Parameters.AddWithValue("delivery_option", delivery_option);
            cmd.Parameters.AddWithValue("price", delivery_price);

            // Sends/executer the quary and returns an int value (the ID). 
            return (int)cmd.ExecuteScalar();
            
            //conn.Close();
        }


        private int InsertSupplier(string name)
        {
            // Create and connect to the database, using the "connString". 
            const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Creates the Quary to be send/executed by the database. 
            // "RETURNING order_id" returns the ID.
            using var cmd = new NpgsqlCommand(@"
            INSERT INTO supplier (name)
            VALUES (@name)
            ON CONFLICT (name) DO NOTHING
            RETURNING supplier_id", conn);

            // Fills up the quary with the data needed. 
            cmd.Parameters.AddWithValue("name", name);

            // Sends/executer the quary and returns an int value (the ID). 
            var result = cmd.ExecuteScalar();

            // Check if still works?
            if (result != null)
            {
                return (int)result;
            }

            // Creates the Quary to be send/executed by the database. 
            using var fetchCmd = new NpgsqlCommand("SELECT supplier_id FROM supplier WHERE name = @name", conn);

            // Fills up the quary with the data needed. 
            fetchCmd.Parameters.AddWithValue("name", name);

            // Sends/executer the quary and returns an int value (the ID).
            return (int)fetchCmd.ExecuteScalar();

            //conn.Close();
        }





        public int Get_ReturnedItemList(string reason, string return_status, DateTime processed_on, int quantity_returned, int order_id, int item_id)
        {
            // Create and connect to the database, using the "connString". 
            const string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // Creates the Quary to be send/executed by the database. 
            // "RETURNING order_id" returns the ID.
            using var cmd = new NpgsqlCommand(@"
            INSERT INTO returned_item_list (order_id, item_id, reason, return_status, processed_on, quantity_returned) 
            VALUES (@order_id, @item_id, @reason, @return_status, @processed_on, @quantity_returned) 
            RETURNING return_id", conn);

            // Fills up the quary with the data needed. 
            cmd.Parameters.AddWithValue("order_id", order_id);
            cmd.Parameters.AddWithValue("item_id", item_id);
            cmd.Parameters.AddWithValue("reason", reason);
            cmd.Parameters.AddWithValue("return_status", return_status);
            cmd.Parameters.AddWithValue("processed_on", processed_on);
            cmd.Parameters.AddWithValue("quantity_returned", quantity_returned);

            // Sends/executer the quary and returns an int value (the ID).
            return (int)cmd.ExecuteScalar();
        }













        // NEEDS HEAVY reworking. 
        public string ReceiveOrder(int ID)
        {
            // Defines the PostgreSQL connection string

            string connString = "Host=localhost;Username=your_user;Password=your_pass;Database=OMS";

            // Creates and opens a connection to the database
            using var conn = new NpgsqlConnection(connString);
            conn.Open();

            // SQL query to get order details by order_id
            string query = @"
            SELECT status, created_on, total, shipping_address
            FROM orders
            WHERE order_id = @ID";

            // Prepares the SQL command with the query and connection
            using var cmd = new NpgsqlCommand(query, conn);

            // Adds parameter to prevent SQL injection
            cmd.Parameters.AddWithValue("ID", ID);

            // Executes the command and retrieve the results
            using var reader = cmd.ExecuteReader();

            // Return string here????
        if (reader.Read())
        {
            string status = reader.GetString(0);
            DateTime createdOn = reader.GetDateTime(1);
            decimal total = reader.GetDecimal(2);
            string address = reader.GetString(3);

            return $"Order #{ID}\nDate: {createdOn}\nStatus: {status}\nTotal: {total:C}\nAddress: {address}";
        }
        else
        {
            throw new Exception("Order not found.");
        }

        catch (Exception ex)
            {
            return $"Error: {ex.Message}";
            }

    }

}





