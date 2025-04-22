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
    /// <c> Addiliation : </c> <br/>  
    /// A class that contains the informations related to an affiliation like instituts, companies or groups. <br/>
    /// </summary>
    public class Affiliation
    {
        public int CVR;
        public string name;
        public Address address;

        public Affiliation(int CVR, string name, string road, string zip, string country, string city)
        {
            this.CVR = CVR;
            this.name = name;
            this.address = new Address(road, zip, country, city);
        }

        public Affiliation(int CVR, string name, Address address)
        {
            this.CVR = CVR;
            this.name = name;
            this.address = address;
        }

    }


}
