using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.DataTypes
{
    /// <summary>
    /// <c> Address : </c> <br/>  
    /// A class that contains the informations related to an specific address. <br/>  
    /// </summary>
    public class Address
    {
        public string road;
        public int zip;
        public string country;
        public string city;


        public Address(string road, int zip, string country, string city)
        {
            this.road = road;
            this.zip = zip;
            this.country = country;
            this.city = city;
        }

        public Address(Address address)
        {
            road = address.road;
            zip = address.zip;
            country = address.country;
            city = address.city;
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


