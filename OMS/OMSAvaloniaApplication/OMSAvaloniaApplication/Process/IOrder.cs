using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    public interface IOrder
    {

        public int Get_Order_ID();
        public int Get_Customer_ID();


        public Customer Get_customer_info();
        public List<Item> Get_item_List();
        public Address Get_shipping_Address();

        public OrderStatus Get_order_status();


        public double Get_procent_discount();
        public double Get_flat_discount();
        public double Get_price_Total();
        public double Get_tariff();
        public double Get_vat_Total();


        public void Set_procent_discount(double procent_discount);
        public void Set_flat_discount(double flat_discount);
        public void Set_tariff(double tariff);
        public void Set_vat(double tariff);



        public void Set_customer_info(Customer new_customer_info);
        public void Set_item_List(List<Item> new_item_List);
        public void Set_shipping_Address(Address new_shipping_Address);
        public void AddTo_item_List(Item new_item);



    }
}
