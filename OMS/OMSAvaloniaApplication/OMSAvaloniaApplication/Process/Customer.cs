using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OMSAvaloniaApplication.Process
{
    /// <summary>
    /// <c> Customer : </c> <br/>  
    /// A class that contains the informations related to an specific customer, such as customer, address and affiliation. <br/>  
    /// </summary>
    public class Customer
    {
        public ulong costumer_ID;
        public CustomerType customer_type;
        public string first_name;
        public string last_name;
        public string email;
        public int phone_number;
        public Address address;
        public Affiliation? affiliation;

        public Customer(ulong costumer_ID, CustomerType customer_type, string first_name, string last_name, string email, int phone_number, string road, string zip, string country, string city)
        {
            this.costumer_ID = costumer_ID;
            this.customer_type = customer_type;
            this.first_name = first_name;
            this.last_name = last_name;
            this.email = email;
            this.phone_number = phone_number;
            this.address = new Address(road, zip, country, city);
        }

        public Customer(ulong costumer_ID, CustomerType customer_type, string first_name, string last_name, string email, int phone_number, Address address)
        {
            this.costumer_ID = costumer_ID;
            this.customer_type = customer_type;
            this.first_name = first_name;
            this.last_name = last_name;
            this.email = email;
            this.phone_number = phone_number;
            this.address = address;
        }

        public Customer(ulong costumer_ID, CustomerType customer_type, string first_name, string last_name, string email, int phone_number, string road, string zip, string country, string city, Affiliation affiliation)
        {
            this.costumer_ID = costumer_ID;
            this.customer_type = customer_type;
            this.first_name = first_name;
            this.last_name = last_name;
            this.email = email;
            this.phone_number = phone_number;
            this.address = new Address(road, zip, country, city);
            this.affiliation = affiliation;
        }

        public Customer(ulong costumer_ID, CustomerType customer_type, string first_name, string last_name, string email, int phone_number, Address address, Affiliation affiliation)
        {
            this.costumer_ID = costumer_ID;
            this.customer_type = customer_type;
            this.first_name = first_name;
            this.last_name = last_name;
            this.email = email;
            this.phone_number = phone_number;
            this.address = address;
            this.affiliation = affiliation;
        }

    }


    /// <summary>
    /// <c> CustomerType : </c> <br/>  
    /// A enum indicating the type of customer. <br/>
    /// </summary>
    public enum CustomerType
    {
        Private,
        Business,
        Public
    }



}
