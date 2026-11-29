using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSystem
{
    internal class UserDetail
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        
        private static string uname;

        public void setUname(string name)
        {
            uname = name;
        }
        public string getUname()
        {
            return uname;
        }
    }
}
