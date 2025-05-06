using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.DataTypes
{
    public class Shipping
    {
        public int shipping_ID;
        public Shipping_Option shipping_option;
        public string tracking_number;

        public Shipping(Shipping_Option shipping_option, string tracking_number)
        {
            shipping_ID = -1;
            this.shipping_option = shipping_option;
            this.tracking_number = tracking_number;
        }


        public Shipping(int shipping_ID, Shipping_Option shipping_option, string tracking_number)
        {
            this.shipping_ID = shipping_ID;
            this.shipping_option = shipping_option;
            this.tracking_number = tracking_number;
        }




    }
}
