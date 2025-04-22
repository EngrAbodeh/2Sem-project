using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    /// <summary>
    /// <c> Product : </c> <br/>  
    /// A class that contains the informations related to an specific product, such as product Id, name, price, quantity, status and return status. <br/>  
    /// </summary>
    public class Product
    {
        public ulong product_ID;
        public string name;
        public double price;
        public int vat;

        // The quantity of this product. 
        public int quantity;

        // The status of the product, in regards to an order. 
        public ProductStatus status;

        // The number of products returned. 
        public int returned_quantity;

        // The status of a return-request. 
        public ReturnStatus returned_status;


        public Product (ulong product_ID, string name, double price, int quantity, int vat)
        {
            this.product_ID = product_ID;
            this.name = name;
            this.price = price;
            this.quantity = quantity;
            this.vat = vat;

            // The status is set to "Awaiting" by default, ready to be processed.  
            this.status = new ProductStatus();
            this.status = ProductStatus.Awaiting;

            // The return-status is set to "None" by default, since no return request has been made.  
            this.returned_status = new ReturnStatus();
            this.returned_status = ReturnStatus.None;
            this.returned_quantity = 0;
        }

        public Product(ulong product_ID, string name, double price, int quantity, int vat, ProductStatus status)
        {
            this.product_ID = product_ID;
            this.name = name;
            this.price = price;
            this.quantity = quantity;
            this.vat = vat;

            // The status is set based on the parameter. 
            this.status = new ProductStatus();
            this.status = status;

            // The return-status is set to "None" by default, since no return request has been made.  
            this.returned_status = new ReturnStatus();
            this.returned_status = ReturnStatus.None;
            this.returned_quantity = 0;
        }

        public Product(ulong product_ID, string name, double price, int quantity, int vat, ProductStatus status, ReturnStatus returned_status, int returned_quantity)
        {
            this.product_ID = product_ID;
            this.name = name;
            this.price = price;
            this.quantity = quantity;
            this.vat = vat;

            // The status is set based on the parameter. 
            this.status = new ProductStatus();
            this.status = status;

            // The return-status is set based on the parameter.  
            this.returned_status = new ReturnStatus();
            this.returned_status = returned_status;
            this.returned_quantity = returned_quantity;
        }



    }


    /// <summary>
    /// <c> ProductStatus : </c> <br/>  
    /// A enum indicating the status of a product in relation to an order. <br/>
    /// </summary>
    public enum ProductStatus
    {
        Awaiting,
        Ordered,
        Backorder,
        Processing,
        Packing,
        Shipped,
        Delivered
    }


    /// <summary>
    /// <c> ReturnStatus : </c> <br/>  
    /// A enum indicating the status of return-request of a product, in relation to an order. <br/>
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
