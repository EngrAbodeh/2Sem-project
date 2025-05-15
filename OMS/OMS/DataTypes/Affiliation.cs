using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OMS.DataTypes
{


    /// <summary>
    /// <c> Addiliation : </c> <br/>  
    /// A class that contains the informations related to an affiliation like instituts, companies or groups. <br/>
    /// </summary>
    public class Affiliation : IComparable<Affiliation>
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




        public int CompareTo(Affiliation? affiliation_1)
        {
            if (affiliation_1 == null) return 1;

            if ((this.CVR - affiliation_1.CVR) != 0)
            {
                return this.CVR - affiliation_1.CVR;
            }
            else if (string.Compare(this.name, affiliation_1.name) != 0)
            {
                return string.Compare(this.name, affiliation_1.name);
            }
            else if (address.CompareTo(affiliation_1.address) != 0)
            {
                return address.CompareTo(affiliation_1.address);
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
            string[] temp_string_1 = new string[2];

            string[] temp_string_2 = address.ToString_Array(assign_string);

            string[] stringArray = new string[temp_string_1.Length + temp_string_2.Length];

            temp_string_1[0] = "CVR " + assign_string + " " + this.CVR;
            temp_string_1[1] = "name " + assign_string + " " + this.name;

            stringArray = temp_string_1.Concat(temp_string_2).ToArray();

            return stringArray;
        }

    }


}
