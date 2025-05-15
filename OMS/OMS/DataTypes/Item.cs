using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.DataTypes
{
    /// <summary>
    /// <c> Item : </c> <br/>  
    /// A class that contains the informations related to an specific item, such as item Id, name, price, quantity, status and return status. <br/>  
    /// </summary>
    public class Item
    {
        public int product_ID;
        public string name;
        public double price_per_unit;
        public double procent_discount;
        public double flat_discount;
        public double vat_procent;

        // The quantity of this item. 
        public int quantity;

        // The status of the item, in regards to an order. 
        public ItemStatus status;

        // The number of items returned. 
        public int returned_quantity;

        // The status of a return-request. 
        public ReturnStatus returned_status;


        public Item(int product_ID, double price, int quantity, double vat_procent = 0.0D)
        {
            this.product_ID = product_ID;
            this.quantity = quantity;
            price_per_unit = price;
            procent_discount = 0.0;
            flat_discount = 0.0;
            this.vat_procent = vat_procent;


            // The status is set to "Awaiting" by default, ready to be processed.  
            status = new ItemStatus();
            status = ItemStatus.Awaiting;

            // The return-status is set to "None" by default, since no return request has been made.  
            returned_status = new ReturnStatus();
            returned_status = ReturnStatus.None;
            returned_quantity = 0;
        }

        public Item(int product_ID, double price, int quantity, ItemStatus status, double vat_procent = 0.0D)
        {
            this.product_ID = product_ID;
            this.quantity = quantity;
            price_per_unit = price;
            procent_discount = 0.0;
            flat_discount = 0.0;
            this.vat_procent = vat_procent;

            // The status is set based on the parameter. 
            this.status = new ItemStatus();
            this.status = status;

            // The return-status is set to "None" by default, since no return request has been made.  
            returned_status = new ReturnStatus();
            returned_status = ReturnStatus.None;
            returned_quantity = 0;
        }

        public Item(int product_ID, double price, int quantity, ItemStatus status, ReturnStatus returned_status, int returned_quantity, double vat_procent = 0.0D)
        {
            this.product_ID = product_ID;
            this.quantity = quantity;
            price_per_unit = price;
            procent_discount = 0.0;
            flat_discount = 0.0;
            this.vat_procent = vat_procent;

            // The status is set based on the parameter. 
            this.status = new ItemStatus();
            this.status = status;

            // The return-status is set based on the parameter.  
            this.returned_status = new ReturnStatus();
            this.returned_status = returned_status;
            this.returned_quantity = returned_quantity;
        }




        public static int Compare(Item item_1, Item item_2)
        {


            return 0;
        }


        public override string ToString()
        {
            return ToString_Custom(":", "\n");
        }


        public string ToString_Custom(string assign_string = ":", string separator_string = "\n")
        {
            return String.Join(separator_string, ToString_Array(assign_string));
        }


        public string[] ToString_Array(string assign_string = ":")
        {
            string[] temp_string_1 = new string[10];

            string[] stringArray = new string[temp_string_1.Length];

            temp_string_1[0] = "Product ID " + assign_string + " " + this.product_ID;
            temp_string_1[1] = "Product Name " + assign_string + " " + this.name;
            temp_string_1[2] = "Price per " + assign_string + " " + this.price_per_unit;
            temp_string_1[3] = "Discount % " + assign_string + " " + this.procent_discount;
            temp_string_1[4] = "Discount flat " + assign_string + " " + this.flat_discount;
            temp_string_1[5] = "VAT % " + assign_string + " " + this.vat_procent;
            temp_string_1[6] = "Quantity " + assign_string + " " + this.quantity;
            temp_string_1[7] = "Status " + assign_string + " " + this.status.ToString();
            temp_string_1[8] = "Quantity returned " + assign_string + " " + this.returned_quantity;
            temp_string_1[9] = "Return status " + assign_string + " " + this.returned_status.ToString();

            stringArray = temp_string_1;

            return stringArray;
        }

        ItemStatus Awaiting = (ItemStatus)Enum.Parse(typeof(ItemStatus), "Awaiting");
        ItemStatus Ordered = (ItemStatus)Enum.Parse(typeof(ItemStatus), "Ordered");
        ItemStatus Backorder = (ItemStatus)Enum.Parse(typeof(ItemStatus), "Backorder");
        ItemStatus Processing = (ItemStatus)Enum.Parse(typeof(ItemStatus), "Processing");
        ItemStatus Packing = (ItemStatus)Enum.Parse(typeof(ItemStatus), "Packing");
        ItemStatus Shipped = (ItemStatus)Enum.Parse(typeof(ItemStatus), "Shipped");
        ItemStatus Delivered = (ItemStatus)Enum.Parse(typeof(ItemStatus), "Delivered");

        /// <summary>
        /// <c> ItemStatus : </c> <br/>  
        /// A enum indicating the status of a item in relation to an order. <br/>
        /// </summary>
        public enum ItemStatus
        {
            Awaiting,
            Ordered,
            Backorder,
            Processing,
            Packing,
            Shipped,
            Delivered
        }

        ReturnStatus None = (ReturnStatus)Enum.Parse(typeof(ReturnStatus), "None");
        ReturnStatus Requested = (ReturnStatus)Enum.Parse(typeof(ReturnStatus), "Requested");
        ReturnStatus Confirmed = (ReturnStatus)Enum.Parse(typeof(ReturnStatus), "Confirmed");
        ReturnStatus Returned = (ReturnStatus)Enum.Parse(typeof(ReturnStatus), "Returned");
        ReturnStatus Accepted = (ReturnStatus)Enum.Parse(typeof(ReturnStatus), "Accepted");
        ReturnStatus Replaced = (ReturnStatus)Enum.Parse(typeof(ReturnStatus), "Replaced");
        ReturnStatus Refunded = (ReturnStatus)Enum.Parse(typeof(ReturnStatus), "Refunded");
        ReturnStatus Denied = (ReturnStatus)Enum.Parse(typeof(ReturnStatus), "Denied");

        /// <summary>
        /// <c> ReturnStatus : </c> <br/>  
        /// A enum indicating the status of return-request of a item, in relation to an order. <br/>
        /// </summary>
        public enum ReturnStatus
        {
            None,
            Requested,
            Confirmed,
            Returned,
            Accepted,
            Replaced,
            Refunded,
            Denied
        }
    }
}
