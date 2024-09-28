using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using cibusAddFoodsToDatabase.core.db_mysql.models;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    static class cStoreProcedures
    {
        // cusers
        //-------------------------------------------------------
      /*  static public bool CreateUser(string uname_a, string ufullname_a, int ulevel_a, string ucomment_a)
        {
            var uname = new MySqlParameter("uname", uname_a);
            var ufullname = new MySqlParameter("ufullname", ufullname_a);
            var ulevel = new MySqlParameter("ulevel", ulevel_a.ToString());
            var ucomment = new MySqlParameter("ucomment", ucomment_a);
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    context.Database.ExecuteSqlRaw("CALL CreateUser(@uname, @ufullname, @ulevel, @ucomment)", 
                           parameters: new[] { uname, ufullname, ulevel, ucomment });
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis\nNem tudta az új User-t hozzáadni\nMár van hasonló nevü.");
                return false;
            }
        }*/
        //-------------------------------------------------------
       /* static public bool DeleteUser(int uid_a)
        {
            var uid = new MySqlParameter("uid", uid_a.ToString());            
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    context.Database.ExecuteSqlRaw("CALL DeleteUser(@uid)",
                      parameters: new[] { uid });
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + $"\nAdatbázis HIBA\nNem tudta a User-t törölni uid: {uid_a}");
                return false;
            }
        }*/

        //-------------------------------------------------------
     /*   static public bool UpdateUser(string uname_a, string ufullname_a, int ulevel_a, string ucomment_a)
        {
            var uname = new MySqlParameter("uname", uname_a);
            var ufullname = new MySqlParameter("ufullname", ufullname_a);
            var ulevel = new MySqlParameter("ulevel", ulevel_a.ToString());
            var ucomment = new MySqlParameter("ucomment", ucomment_a);
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    context.Database.ExecuteSqlRaw("CALL UpdateUser(@uname, @ufullname, @ulevel, @ucomment)",
                           parameters: new[] { uname, ufullname, ulevel, ucomment });
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudta az új User-t update-elni/frissíteni.");
                return false;
            }
        }*/

        //-------------------------------------------------------
     /*   static public bool CountUser(out int sumTotal_a, out int countRow_a)
        {
            var param = new MySqlParameter[]
            {
                new MySqlParameter()
                {
                    ParameterName = "@SumTotal",
                    MySqlDbType = MySqlDbType.Int32,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = 0,
                },
                new MySqlParameter()
                {
                    ParameterName = "@CountRow",
                    MySqlDbType = MySqlDbType.Int32,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = 0,
                }
            };
            sumTotal_a = 0;
            countRow_a = 0;
            try
            {               
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    int tt = context.Database.ExecuteSqlRaw("CALL CountUser(@SumTotal, @CountRow)",
                           parameters: param);
                    sumTotal_a = Convert.ToInt32(param[0].Value);
                    countRow_a = Convert.ToInt32(param[1].Value);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a User számot.");
                return false;
            }
        }*/

        //-------------------------------------------------------
     /*   static public List<cUser> SelectUsersAll()
        {
            var param = new MySqlParameter[]
            {
                new MySqlParameter()
                {
                    ParameterName = "@SumTotal",
                    MySqlDbType = MySqlDbType.Int32,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = 0,
                },
                new MySqlParameter()
                {
                    ParameterName = "@CountRow",
                    MySqlDbType = MySqlDbType.Int32,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = 0,
                }
            };
          
            try
            {
                List<cUser> result = null;
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    result = context.User.FromSqlRaw("CALL SelectUserAll()");                    
                }
                //return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Users listázni.");
               // return false;
            }
        }*/
    }
}
