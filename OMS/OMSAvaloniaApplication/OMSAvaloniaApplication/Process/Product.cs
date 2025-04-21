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
        public int quantity;
        public ProductStatus status;
        public int vat;
        public int returned_quantity;
        public ReturnStatus returned_status;

        public Product (ulong product_ID, string name, double price, int quantity, int vat)
        {
            this.product_ID = product_ID;
            this.name = name;
            this.price = price;
            this.quantity = quantity;
            this.vat = vat;
            this.status = new ProductStatus();
            this.status = ProductStatus.Awaiting;
            this.returned_quantity = 0;
            this.returned_status = new ReturnStatus();
            this.returned_status = ReturnStatus.None;
        }

        public Product(ulong product_ID, string name, double price, int quantity, int vat, ProductStatus status)
        {
            this.product_ID = product_ID;
            this.name = name;
            this.price = price;
            this.quantity = quantity;
            this.vat = vat;
            this.status = status;
            this.returned_quantity = 0;
            this.returned_status = new ReturnStatus();
            this.returned_status = ReturnStatus.None;
        }



    }


    public enum ProductStatus
    {
        Awaiting,
        Ordered,
        Processing,
        Packing,
        Shipped,
        Delivered
    }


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
