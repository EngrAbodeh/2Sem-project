using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSAvaloniaApplication.DataTypes
{
    internal class User
    {

        private int user_ID;
        private string user_name;
        private Security_Role security_role;




        public User()
        {
            this.user_ID = -1;
            this.user_name = string.Empty;
            this.security_role = Security_Role.Customer;
        }

        public User(int user_ID, string user_name, Security_Role security_role)
        {
            this.user_ID = -1;
            this.user_name = string.Empty;
            this.security_role = Security_Role.Customer;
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



    public enum Security_Role
    {
        Admin,
        Super_User,
        Basic_User,
        Customer
    }




}
