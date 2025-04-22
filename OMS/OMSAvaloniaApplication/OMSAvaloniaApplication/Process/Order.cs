using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    /// <summary>
    /// <c> Order : </c> <br/>  
    /// A class that contains the informations related to an specific order, such as customer, products and shipping address. <br/>  
    /// </summary>
    public class Order
    {
        public ulong order_ID;
        public Customer customer_info;
        public List<Product>? product_List;
        public Address? shipping_Address;
        public OrderStatus status;
        public int tariff;

        
        public Order(ulong order_ID, Customer customer_info, List<Product> product_List, int tariff)
        {
            this.order_ID = order_ID;
            this.customer_info = customer_info;
            this.product_List = product_List;
            this.shipping_Address = customer_info.address;
            this.status = new OrderStatus();
            this.status = OrderStatus.Awaiting;
            this.tariff = tariff;
        }

        
        public Order(ulong order_ID, Customer customer_info, Product product, int tariff)
        {
            this.order_ID = order_ID;
            this.customer_info = customer_info;
            this.product_List.Add(product);
            this.shipping_Address = shipping_Address;
            this.status = status;
            this.tariff = tariff;
        }

        
        public Order (ulong order_ID, Customer customer_info, List<Product> product_List, Address shipping_Address, OrderStatus status, int tariff)
        {
            this.order_ID = order_ID;
            this.customer_info = customer_info; 
            this.product_List = product_List;
            this.shipping_Address = shipping_Address;
            this.status = status;
            this.tariff = tariff;
        }

        
        public Order(ulong order_ID, Customer customer_info, List<Product> product_List, OrderStatus status, int tariff)
        {
            this.order_ID = order_ID;
            this.customer_info = customer_info;
            this.product_List = product_List;
            this.shipping_Address = customer_info.address;
            this.status = status;
            this.tariff = tariff;
        }

        
        public Order(ulong order_ID, Customer customer_info, Product product, Address shipping_Address, OrderStatus status, int tariff)
        {
            this.order_ID = order_ID;
            this.customer_info = customer_info;
            this.product_List.Add(product);
            this.shipping_Address = shipping_Address;
            this.status = status;
            this.tariff = tariff;
        }

        
        public Order(ulong order_ID, Customer customer_info, Product product, OrderStatus status, int tariff)
        {
            this.order_ID = order_ID;
            this.customer_info = customer_info;
            this.product_List.Add(product);
            this.shipping_Address = customer_info.address;
            this.status = status;
            this.tariff = tariff;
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
    


}

