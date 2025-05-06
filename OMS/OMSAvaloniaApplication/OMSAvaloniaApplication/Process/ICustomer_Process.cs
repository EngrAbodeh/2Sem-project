using OMSAvaloniaApplication.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.Process
{
    internal interface ICustomer_Process
    {




        public int Create_Customer(CustomerType customer_type, string first_name, string last_name, string email, int phone_number, Address address);

        public int Create_Customer(CustomerType customer_type, string first_name, string last_name, string email, int phone_number, Address address, Affiliation affiliation);


        public int Create_Affiliation(int CVR, string name, Address address);

        public int Create_Affiliation(int CVR, string name, string road, int zip, string country, string city);

















    }
}
