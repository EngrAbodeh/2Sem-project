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
    public class Customer : Address
    {
        public ulong costumer_ID;
        public string first_name;
        public string last_name;
        public string email;
        public int phone_number;
        public CustomerType customer_type;
        public Affiliation? affiliation;

        public Customer(ulong costumer_ID, CustomerType customer_type, string First_name, string Last_name, string email, int phone_number, string road, int zip, string country, string city) : base(road, zip, country, city)
        {
            this.costumer_ID = costumer_ID;
            this.customer_type = customer_type;
            this.first_name = First_name;
            this.last_name = Last_name;
            this.email = email;
            this.phone_number = phone_number;
        }

        public Customer(ulong costumer_ID, CustomerType customer_type, string First_name, string Last_name, string email, int phone_number, Affiliation affiliation, string road, int zip, string country, string city) : base(road, zip, country, city)
        {
            this.costumer_ID = costumer_ID;
            this.customer_type = customer_type;
            this.first_name = First_name;
            this.last_name = Last_name;
            this.email = email;
            this.phone_number = phone_number;
            this.affiliation = affiliation;
        }

        public Customer(ulong costumer_ID, CustomerType customer_type, string First_name, string Last_name, string email, int phone_number, Affiliation affiliation, Address address) : base(address)
        {
            this.costumer_ID = costumer_ID;
            this.customer_type = customer_type;
            this.first_name = First_name;
            this.last_name = Last_name;
            this.email = email;
            this.phone_number = phone_number;
            this.affiliation = affiliation;
        }

        // make a return method that returns address. 

    }

    // Add summary.
    /// <summary>
    /// 
    /// </summary>
    public class Affiliation : Address
    {
        public int CVR;
        public string name;

        public Affiliation(int CVR, string name, string road, int zip, string country, string city) : base(road, zip, country, city)
        {
            this.CVR = CVR;
            this.name = name;
        }

        // make a return method that returns address. 

    }

    // Tilføj summary
    public enum CustomerType
    {
        Private,
        Business,
        Public
    }



}
