using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    /// <summary>
    /// <c> Order_Data : </c> <br/>  
    /// A class that contains the informations related to an specific order, such as customer informations, items and shipping address. <br/>  
    /// </summary>
    public class Order_Data
    {

        protected Customer customer_info;
        protected List<Item> item_List;
        protected Address shipping_Address;

        protected OrderStatus status;
        protected Shipping_Options shipping_Options;

        protected double procent_discount;
        protected double flat_discount;
        protected double price_Total;
        protected double vat_Total;



        public Order_Data (Customer customer_info, List<Item> item_List)
        {
            this.customer_info = customer_info;
            this.item_List = item_List;
            this.shipping_Address = customer_info.address;
            this.status = OrderStatus.Awaiting;

            this.procent_discount = 0.0D;
            this.flat_discount = 0.0D;
            this.price_Total = 0.0D;
            this.vat_Total = 0.0D;
        }

        
        public Order_Data (Customer customer_info, List<Item> item_List, Address shipping_Address)
        {
            this.customer_info = customer_info; 
            this.item_List = item_List;
            this.shipping_Address = shipping_Address;
            this.status = OrderStatus.Awaiting;

            this.procent_discount = 0.0D;
            this.flat_discount = 0.0D;
            this.price_Total = 0.0D;
            this.vat_Total = 0.0D;
        }




    }



    /// <summary>
    /// <c> OrderStatus : </c> <br/>  
    /// A enum indicating the overall status of a order. <br/>
    /// </summary>
    public enum OrderStatus
    {
        Awaiting, 
        Ordered,
        Processing,
        Packing,
        Shipped,
        Delivered
    }
    public enum Shipping_Options
    {
        Nearest_postbox, At_home
    }
}

