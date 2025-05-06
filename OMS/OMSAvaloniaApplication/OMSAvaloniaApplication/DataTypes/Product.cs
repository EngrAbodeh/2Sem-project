using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.DataTypes
{
    internal class Product
    {

        private int product_ID;
        private string product_name;
        private int avalible_quantity;
        private int stock_quantity;


        public Product() 
        {
            this.product_ID = -1;
            this.product_name = string.Empty;
            this.avalible_quantity = 0;
            this.stock_quantity = 0;
        }

        public Product(int product_ID, string product_name, int avalible_quantity, int stock_quantity)
        {
            this.product_ID = product_ID;
            this.product_name = product_name;
            this.avalible_quantity = avalible_quantity;
            this.stock_quantity = stock_quantity;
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
}
