using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    /// <summary>
    /// <c> Order : </c> <br/>  
    /// A class that represent a specific order in the OMS system. <br/>  
    /// </summary>
    public class Order : Order_Data, IOrder 
    {
        private int order_ID;
        private int customer_ID;



        public Order(Customer customer_info, List<Item> item_List) : base(customer_info, item_List)
        {
            this.order_ID = -1;
            this.customer_ID = -1;
        }

        public Order(int order_ID, int customer_ID, Customer customer_info, List<Item> item_List) : base( customer_info, item_List)
        {
            this.order_ID = order_ID; 
            this.customer_ID = customer_ID;
        }


        public Order(int order_ID, int customer_ID, Customer customer_info, List<Item> item_List, Address shipping_Address) : base(customer_info, item_List)
        {
            this.order_ID = order_ID;
            this.customer_ID = customer_ID;
        }




        public int Get_Order_ID()
        {
            return order_ID;
        }

        public int Get_Customer_ID()
        {
            return customer_ID;
        }



        public Customer Get_customer_info()
        {
            return (Customer) customer_info;
        }

        public List<Item> Get_item_List()
        {
            return item_List;
        }

        public Address Get_shipping_Address()
        {
            return shipping_Address;
        }


        public OrderStatus Get_order_status()
        {
            return status;
        }





        public double Get_procent_discount()
        {
            return procent_discount;
        }

        public double Get_flat_discount()
        {
            return flat_discount;
        }

        public double Get_price_Total()
        {
            price_Total = Calculate_price_Total();
            return price_Total;
        }

        public double Get_tariff()
        {
            return tariff;
        }

        public double Get_vat_Total()
        {

            return vat;
        }




        private double Calculate_price_Total()
        {
            double temp_price_Total = 0;

            double temp_itemPrice = 0;
            foreach (Item item in item_List)
            {
                temp_itemPrice = (item.price_per_unit * (double)item.quantity) * (1.0D + item.procent_discount) - item.flat_discount;
                temp_price_Total += temp_itemPrice;
            }

            temp_price_Total = (temp_price_Total * procent_discount) - flat_discount;

            return temp_price_Total;
        }


        private double Calculate_vat_Total()
        {

        }




        public void Set_procent_discount(double procent_discount)
        {
            try
            {
                if ( <)
                {

                }
            }
        }

        public void Set_flat_discount(double flat_discount)
        {

        }

        public void Set_tariff(double tariff)
        {

        }

        public void Set_vat_procent(double tariff)
        {

        }




        public void Set_customer_info(Customer new_customer_info)
        {

        }

        public void Set_item_List(List<Item> new_item_List)
        {

        }

        public void Set_shipping_Address(Address new_shipping_Address)
        {

        }

        public void AddTo_item_List(Item new_item)
        {

        }





    }



}

