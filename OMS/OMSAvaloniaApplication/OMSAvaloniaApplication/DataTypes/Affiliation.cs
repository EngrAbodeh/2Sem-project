using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OMSAvaloniaApplication.DataTypes
{


    /// <summary>
    /// <c> Addiliation : </c> <br/>  
    /// A class that contains the informations related to an affiliation like instituts, companies or groups. <br/>
    /// </summary>
    public class Affiliation
    {
        public int CVR;
        public string name;
        public Address address;

        public Affiliation(int CVR, string name, string road, int zip, string country, string city)
        {
            this.CVR = CVR;
            this.name = name;
            address = new Address(road, zip, country, city);
        }

        public Affiliation(int CVR, string name, Address address)
        {
            this.CVR = CVR;
            this.name = name;
            this.address = address;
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
