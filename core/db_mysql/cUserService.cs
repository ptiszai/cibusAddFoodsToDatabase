using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//https://andrewhalil.com/2021/04/24/using-sql-stored-procedures-with-entity-framework-core/
namespace cibusAddFoodsToDatabase.core
{
    public class cUserService : cUserInterface
    {
        //private CibusContext db;

        public cUserService()
        {
           // db = _db;
        }

        //-------------------------------------------------------
        public bool CreateUser(string uname_a, string ufullname_a, int ulevel_a, string ucomment_a)
        {
            var uname = new MySqlParameter("uname", uname_a);
            var ufullname = new MySqlParameter("ufullname", ufullname_a);
            var ulevel = new MySqlParameter("ulevel", ulevel_a.ToString());
            var ucomment = new MySqlParameter("ucomment", ucomment_a);
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
              /*      context.Database.ExecuteSqlRaw("CALL CreateUser(@uname, @ufullname, @ulevel, @ucomment)",
                           parameters: new[] { uname, ufullname, ulevel, ucomment });
              */
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis\nNem tudta az új User-t hozzáadni\nMár van hasonló nevü.");
                return false;
            }
        }

        //-------------------------------------------------------
        public bool DeleteUser(int uid_a)
        {
            var uid = new MySqlParameter("uid", uid_a.ToString());
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
               /*     context.Database.ExecuteSqlRaw("CALL DeleteUser(@uid)",
                      parameters: new[] { uid });
               */
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + $"\nAdatbázis HIBA\nNem tudta a User-t törölni uid: {uid_a}");
                return false;
            }
        }

        //-------------------------------------------------------
        public bool UpdateUser(string uname_a, string ufullname_a, int ulevel_a, string ucomment_a)
        {
            var uname = new MySqlParameter("uname", uname_a);
            var ufullname = new MySqlParameter("ufullname", ufullname_a);
            var ulevel = new MySqlParameter("ulevel", ulevel_a.ToString());
            var ucomment = new MySqlParameter("ucomment", ucomment_a);
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
               /*     context.Database.ExecuteSqlRaw("CALL UpdateUser(@uname, @ufullname, @ulevel, @ucomment)",
                           parameters: new[] { uname, ufullname, ulevel, ucomment });
               */
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudta az új User-t update-elni/frissíteni.");
                return false;
            }
        }

        //-------------------------------------------------------
        public bool CountUser(out int sumTotal_a, out int countRow_a)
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
                 /*   int tt = context.Database.ExecuteSqlRaw("CALL CountUser(@SumTotal, @CountRow)",
                           parameters: param);
                    sumTotal_a = Convert.ToInt32(param[0].Value);
                    countRow_a = Convert.ToInt32(param[1].Value);
                 */
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a User számot.");
                return false;
            }
        }

        //-------------------------------------------------------
        public List<cUser> GetcUserAllList() 
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {

                    //return db.User.FromSqlRaw( "SELECT * FROM cusers").ToList();
                    // return context.cusers.FromSqlRaw("CALL SelectUserAll()").ToList();
                    // return  db.User.ExecuteSqlRawAsync("SELECT * FROM cusers").ToString();
                    return new List<cUser>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Users listázni.");
                return new List<cUser>();
            }
        }

        //-------------------------------------------------------
        public List<cUser> GetUserList(string userName_a)
        {
            try
            {
                var param = new MySqlParameter[]
                {
                    new MySqlParameter()
                    {
                        ParameterName = "userName",
                        MySqlDbType = MySqlDbType.VarChar,
                        Size = 64,
                        Direction = System.Data.ParameterDirection.Input,
                        Value = userName_a
                    }
                };
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    /* var rslt = context.cusers.FromSqlRaw("CALL SelectOneUser(@userName)",
                     parameters: param);
                     return rslt.ToList();*/
                    return new List<cUser>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Users egy name-re (nem talalja) listázni.");
                return new List<cUser>();
            }
        }
        //-------------------------------------------------------
        public cUser UsersingleOrDefaultRecord(string? Uname_a)
        {
            using (var context = new CibusContext(cOptions.MySQLConnectionString!))
            {
                try
                {
                    var track = context.cusers
                        .AsNoTracking()
                        .Where(t => t.uname == Uname_a).SingleOrDefault();
                    if (track != null)
                    {
                        return track;
                    }
                    else
                    {
                        return track;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Track not found but exception thrown " + ex.Message);
                    return null;
                }
            }
        }
    }
}
/*var productList = (from e in db.ProductEntry
  where e.Category == producttype
  select e).ToList();*/

