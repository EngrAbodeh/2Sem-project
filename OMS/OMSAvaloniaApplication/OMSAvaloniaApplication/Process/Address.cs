using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    /// <summary>
    /// <c> Address : </c> <br/>  
    /// A class that contains the informations related to an specific address. <br/>  
    /// </summary>
    public class Address
    {
        public string road;
        public string zip;
        public string country;
        public string city;


        public Address(string road, string zip, string country, string city)
        {
            this.road = road;
            this.zip = zip;
            this.country = country;
            this.city = city;
        }

        public Address(Address address)
        {
            this.road = address.road;
            this.zip = address.zip;
            this.country = address.country;
            this.city = address.city;
        }

    }

}


