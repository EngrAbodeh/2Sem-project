using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OMS.DataTypes.Item;

namespace OMS.DataTypes
{
    internal class User
    {

        private int user_ID;
        private string user_name;
        private Access_Level security_role;




        public User()
        {
            this.user_ID = -1;
            this.user_name = string.Empty;
            this.security_role = Access_Level.Customer;
        }

        public User(int user_ID, string user_name, Access_Level security_role)
        {
            this.user_ID = -1;
            this.user_name = string.Empty;
            this.security_role = Access_Level.Customer;
        }






        public static int Compare(User user_1, User user_2)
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
            string[] temp_string_1 = new string[3];

            string[] stringArray = new string[temp_string_1.Length];

            temp_string_1[0] = "User ID " + assign_string + " " + this.user_ID;
            temp_string_1[1] = "User name " + assign_string + " " + this.user_name;
            temp_string_1[2] = "Security role " + assign_string + " " + this.security_role.ToString();

            stringArray = temp_string_1;

            return stringArray;
        }

        Access_Level Admin = (Access_Level)Enum.Parse(typeof(Access_Level), "Admin");
        Access_Level Super_User = (Access_Level)Enum.Parse(typeof(Access_Level), "Super_User");
        Access_Level Basic_User = (Access_Level)Enum.Parse(typeof(Access_Level), "Basic_User");
        Access_Level Customer = (Access_Level)Enum.Parse(typeof(Access_Level), "Customer");


        public enum Access_Level
        {
            Admin,
            Super_User,
            Basic_User,
            Customer
        }
    }
}
