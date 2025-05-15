using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tmds.DBus.Protocol;

namespace OMS.DataTypes
{
    /// <summary>
    /// <c> Address : </c> <br/>  
    /// A class that contains the informations related to an specific address. <br/>  
    /// </summary>
    public class Address : IComparable<Address>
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




        public int CompareTo(Address? address_1)
        {
            if (address_1 == null) return 1;

            if ( (this.zip - address_1.zip) != 0 )
            {
                return this.zip - address_1.zip;
            }
            else if ( string.Compare(this.country, address_1.country) != 0 )
            {
                return string.Compare(this.country, address_1.country);
            }
            else if (string.Compare(this.city, address_1.city) != 0)
            {
                return string.Compare(this.city, address_1.city);
            }
            else if (string.Compare(this.road, address_1.road) != 0)
            {
                return string.Compare(this.road, address_1.road);
            }
            
            return 0;
        }


        public override string ToString()
        {
            return ToString_Custom(":", "\n");
        }


        public string ToString_Custom(string assign_string = ":", string separator_string = "\n")
        {
            return String.Join(separator_string, ToString_Array(assign_string));
        }


        public string[] ToString_Array(string assign_string = ":")
        {
            string[] temp_string_1 = new string[4];

            string[] stringArray = new string[temp_string_1.Length];

            temp_string_1[0] = "Road " + assign_string + " " + this.road;
            temp_string_1[1] = "ZIP " + assign_string + " " + this.zip;
            temp_string_1[2] = "City " + assign_string + " " + this.city;
            temp_string_1[3] = "Country " + assign_string + " " + this.country;

            stringArray = temp_string_1;

            return stringArray;
        }


    }

}


