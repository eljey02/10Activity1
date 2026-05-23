using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10Activity1
{
    public class Administrator : User
    {
        private string admin_name;

        public Administrator(string name, string id, string pass)
            : base(id, pass)
        {
            admin_name = name;
        }

        public override void updatePassword(string newPassword)
        {
            user_password = newPassword;
            Console.WriteLine("Administrator password updated successfully!");
        }

        public void updateAdminName(string name)
        {
            admin_name = name;
            Console.WriteLine("Administrator name updated successfully!");
        }

        public string getAdminName() => admin_name;
    }
}
