using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.DataTypes
{
    public class Shipping_Option
    {
        public int shipping_option_ID;
        public Delivery_option delivery_option;
        public double shipping_price;
        public string company_name;


        public Shipping_Option(Delivery_option delivery_option, double shipping_price, string company_name)
        {
            shipping_option_ID = -1;
            this.delivery_option = delivery_option;
            this.shipping_price = shipping_price;
            this.company_name = company_name;
        }

        public Shipping_Option(int shipping_option_ID, Delivery_option delivery_option, double shipping_price, string company_name)
        {
            this.shipping_option_ID = shipping_option_ID;
            this.delivery_option = delivery_option;
            this.shipping_price = shipping_price;
            this.company_name = company_name;
        }




        public override int GetHashCode()
        {
            return base.GetHashCode();
        }


        public string ToString(string assign_string = ":")
        {
            return "";
        }


        public string[] ToStringArray(string assign_string = ":", string seperator_string = "\n")
        {
            string[] stringArray = new string[1];
            stringArray[0] = "";
            return stringArray;
        }



    }




    public enum Delivery_option
    {
        Nearest_postbox,
        At_home
    }


}
