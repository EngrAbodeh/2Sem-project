using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OMSAvaloniaApplication.Access;
using OMSAvaloniaApplication.DataTypes;

namespace OMSAvaloniaApplication.Process
{
    public class Process : IProcess
    {

        private static Process process_instance;
        private Access.Access access_instance;
        private Order_Processor order_processor;
        private Customer_Processor customer_processor;
        private Stock_Processor stock_processor;
        private Login_Processor login_processor;





        private Process() 
        {
            this.access_instance = Access.Access.GetInstance();
            this.order_processor = new Order_Processor();
            this.customer_processor = new Customer_Processor();
            this.stock_processor = new Stock_Processor();
            this.login_processor = new Login_Processor();
        }

        public static Process GetInstance()
        {
            if (process_instance == null)
            {
                process_instance = new Process();
            }
            return process_instance;
        }




        public int Create_Order(Customer customer_info, List<Item> item_List, Shipping shipping_info)
        {

        }

        public int Create_Order(Customer customer_info, List<Item> item_List, Shipping shipping_info, Address shipping_address)
        {

        }



        public int Create_Customer(CustomerType customer_type, string first_name, string last_name, string email, int phone_number, Address address)
        {

        }

        public int Create_Customer(CustomerType customer_type, string first_name, string last_name, string email, int phone_number, Address address, Affiliation affiliation)
        {

        }



        public int Create_Product(int product_ID, string product_name, int avalible_quantity, int stock_quantity)
        {

        }



        public int Create_Shipping(Shipping_Option shipping_option, string tracking_number)
        {

        }



        public int Create_Shipping_Options(Delivery_option delivery_option, double shipping_price, string company_name)
        {

        }



        public int Create_Affiliation(int CVR, string name, Address address)
        {

        }

        public int Create_Affiliation(int CVR, string name, string road, int zip, string country, string city)
        {

        }





        // Get methods.
        public Order Get_Order_Info(int order_id)
        {

        }

        public string Get_Order_Info_Str(int order_id)
        {

        }

        public string[] Get_Order_Info_StrArray(int order_id)
        {

        }



        public List<Order> Get_CustomerOrders_List(int customer_id)
        {

        }

        public string Get_CustomerOrders_List_Str(int customer_id)
        {

        }

        public string[] Get_CustomerOrders_List_StrArray(int customer_id)
        {

        }



        public Item Get_OrderItem(int order_id, int item_id)
        {

        }

        public List<Item> Get_OrderItem_List(int order_id)
        {

        }

        public double Get_OrderItem_PricePerUnit(int order_id, int item_id)
        {

        }

        public int Get_OrderItem_Quantity(int order_id, int item_id)
        {

        }

        public ItemStatus Get_OrderItem_Status(int order_id, int item_id)
        {

        }

        public ReturnStatus Get_OrderItem_ReturnedStatus(int order_id, int item_id)
        {

        }

        public int Get_OrderItem_ReturnedQuantity(int order_id, int item_id)
        {

        }



        public Address Get_Order_ShippingAddress(int Order_id)
        {

        }

        public string Get_Order_ShippingAddress_Str(int Order_id)
        {

        }

        public string[] Get_Order_ShippingAddress_StrArray(int Order_id)
        {

        }



        public Customer Get_Customer_Info(int customer_id)
        {

        }

        public string Get_Customer_Info_Str(int customer_id)
        {

        }

        public string[] Get_Customer_Info_StrArray(int customer_id)
        {

        }



        public Product Get_Product(int product_id)
        {

        }

        public List<Product> Get_Product_List()
        {

        }

        public int Get_Product_CurrentlyInstock(int product_id)
        {

        }

        public int Get_Product_CurrentlyAvaliable(int product_id)
        {

        }



        public int Get_Affiliation(int CVR)
        {

        }





        // Update methods.
        public bool Update_Order_Customer(int order_id, int customer_id)
        {

        }

        public bool Update_Order_Address(int order_id, Address shipping_address)
        {

        }

        public bool Update_Order_Status(int order_id, OrderStatus status)
        {

        }

        public bool Update_Order_Procent_Discount(int order_id, double new_procent_discount)
        {

        }

        public bool Update_Order_Flat_Discount(int order_id, double new_flat_discount)
        {

        }


        public bool Add_Order_Procent_Discount(int order_id, double addTo_procent_discount)
        {

        }

        public bool Add_Order_Flat_Discount(int order_id, double addTo_flat_discount)
        {

        }

        public bool Add_Order_Item(int order_id, Item add_Item_to_ItemList)
        {

        }



        public bool Update_Customer_FirstName(int customer_id, string new_firstName)
        {

        }

        public bool Update_Customer_LastName(int customer_id, string new_lastName)
        {

        }

        public bool Update_Customer_Address(int customer_id, Address new_address)
        {

        }

        public bool Update_Customer_Email(int customer_id, string new_email)
        {

        }

        public bool Update_Customer_PhoneNumber(int customer_id, int new_phoneNumber)
        {

        }

        public bool Update_Customer_Type(int customer_id, CustomerType new_type)
        {

        }

        public bool Update_Customer_Affiliation(int customer_id, Affiliation new_affiliation)
        {

        }



        public bool Update_Product_Name(int product_id, string new_name)
        {

        }

        public bool Update_Product_Instock(int product_id, int new_instock)
        {

        }

        public bool Update_Product_Avaliable(int product_id, int new_instock)
        {

        }



        public bool Update_OrderItem_PricePerUnit(int order_id, int item_id, double new_pricePerUnit)
        {

        }

        public bool Update_OrderItem_Quantity(int order_id, int item_id, int new_quantity)
        {

        }

        public bool Update_OrderItem_Status(int order_id, int item_id, ItemStatus new_status)
        {

        }

        public bool Update_OrderItem_ReturnedStatus(int order_id, int item_id, ReturnStatus new_returnedStatus)
        {

        }

        public bool Update_OrderItem_ReturnedQuantity(int order_id, int item_id, int new_returnedQuantity)
        {

        }





        // Delete methods.
        public bool Delete_Order(int order_id)
        {

        }

        public bool Delete_Customer(int customer_id)
        {

        }

        public bool Delete_Product(int product_id)
        {

        }

        public bool Delete_ZIP(int zip)
        {

        }

        public bool Delete_Affiliation(int cvr)
        {

        }

        public bool Delete_OrderItem(int order_id, int item_id)
        {

        }
















    }
}
