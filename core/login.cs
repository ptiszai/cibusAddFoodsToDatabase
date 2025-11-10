//using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core
{
    public class login
    {
        /*      enum Login_enum
              {
                  read,
                  read_writing,
                  super_admin
              }*/

        public cUser? User { get; set; }
        public Login_enum level = Login_enum.read;

        public login() { }
        /*public login(ref cUser user_a)            
        {
            if (user_a != null)
            {
                User = user_a;
                switch (User.ulevel)
                {
                    case 1:
                        level = Login_enum.read_writing;
                        break;
                    case 2:
                        level = Login_enum.super_admin;
                        break;
                    default:
                        level = Login_enum.read;
                        break;
                }
            }
        }*/
        public cUser CurrentUser(string? uname_a)
        {
            cUserService userService = new cUserService();
            //  int sumTotal, countRow;
            //  bool result = userService.CountUser(out sumTotal, out countRow);
            // Console.WriteLine($"sumTotal: {sumTotal}, countRow: {countRow}");
            User = userService.UsersingleOrDefaultRecord(uname_a);
            return User;
        }

        public int GetLevel()
        {
            if (User != null)
            {
                return User.ulevel;
            }
            return 0;
        }
        public string GetUname()        
        {
            if (User != null)
            {
                return User.uname!;
            }
            return "";
        }
        public string GetFullname()
        {
            if (User != null)
            {
                return User.ufullname!;
            }
            return "";
        }
    }
}
