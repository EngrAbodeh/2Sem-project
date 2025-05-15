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
    /// <c> Customer : </c> <br/>  
    /// A class that contains the informations related to an specific customer, such as customer, address and affiliation. <br/>  
    /// </summary>
    public class Customer : IComparable<Customer>
    {
        public CustomerType customer_type;
        public string first_name;
        public string last_name;
        public string email;
        public int phone_number;
        public Address address;
        public Affiliation? affiliation;



        public Customer(CustomerType customer_type, string first_name, string last_name, string email, int phone_number, string road, int zip, string country, string city)
        {
            this.customer_type = customer_type;
            this.first_name = first_name;
            this.last_name = last_name;
            this.email = email;
            this.phone_number = phone_number;
            address = new Address(road, zip, country, city);
        }

        public Customer(CustomerType customer_type, string first_name, string last_name, string email, int phone_number, Address address)
        {
            this.customer_type = customer_type;
            this.first_name = first_name;
            this.last_name = last_name;
            this.email = email;
            this.phone_number = phone_number;
            this.address = address;
        }

        public Customer(CustomerType customer_type, string first_name, string last_name, string email, int phone_number, string road, int zip, string country, string city, Affiliation affiliation)
        {
            this.customer_type = customer_type;
            this.first_name = first_name;
            this.last_name = last_name;
            this.email = email;
            this.phone_number = phone_number;
            address = new Address(road, zip, country, city);
            this.affiliation = affiliation;
        }

        public Customer(CustomerType customer_type, string first_name, string last_name, string email, int phone_number, Address address, Affiliation affiliation)
        {
            this.customer_type = customer_type;
            this.first_name = first_name;
            this.last_name = last_name;
            this.email = email;
            this.phone_number = phone_number;
            this.address = address;
            this.affiliation = affiliation;
        }




        public int CompareTo(Customer? customer_1)
        {
            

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
            string[] temp_string_1 = new string[5];

            string[] temp_string_2 = address.ToString_Array(assign_string);

            string[] stringArray;


            temp_string_1[0] = "Customer type " + assign_string + " " + this.customer_type.ToString();
            temp_string_1[1] = "First name " + assign_string + " " + this.first_name;
            temp_string_1[2] = "Last name " + assign_string + " " + this.last_name;
            temp_string_1[3] = "Email " + assign_string + " " + this.email;
            temp_string_1[4] = "Phone number " + assign_string + " " + this.phone_number;


            if (affiliation != null)
            {
                string[] temp_string_3 = affiliation.ToString_Array(assign_string);

                stringArray = new string[temp_string_1.Length + temp_string_2.Length + temp_string_3.Length];

                stringArray = temp_string_1.Concat(temp_string_2).Concat(temp_string_3).ToArray();
            }
            else
            {
                stringArray = new string[temp_string_1.Length + temp_string_2.Length];

                stringArray = temp_string_1.Concat(temp_string_2).ToArray();
            }

            return stringArray;
        }




        /// <summary>
        /// <c> CustomerType : </c> <br/>  
        /// A enum indicating the type of customer. <br/>
        /// </summary>
        /// 

        CustomerType Private = (CustomerType)Enum.Parse(typeof(CustomerType), "Private");
        CustomerType Buisness = (CustomerType)Enum.Parse(typeof(CustomerType), "Business");
        CustomerType Public = (CustomerType)Enum.Parse(typeof(CustomerType), "Public");
    }

    public enum CustomerType
    {
        Private,
        Business,
        Public
    }
}
