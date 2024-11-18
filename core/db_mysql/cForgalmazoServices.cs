using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public class cForgalmazoServices : cForgalmazoInterface
    {
        public bool CountForgalmazo(out int sumTotal_a)
        {
            var param = new MySqlParameter[]
            {
                new MySqlParameter()
                {
                    ParameterName = "@SumTotal",
                    MySqlDbType = MySqlDbType.Int32,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = 0,
                }
            };
            sumTotal_a = 0;          
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                 /*   int tt = context.Database.ExecuteSqlRaw("CALL CountForgalmazo(@SumTotal)",
                           parameters: param);
                    sumTotal_a = Convert.ToInt32(param[0].Value);  
                 */
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Forgalmazo számát.");
                return false;
            }
        }
        //-------------------------------------------------------
        public bool CreateForgalmazo(string nev_a, string shortname_a, string cim_a, string url_a, string adoszam_a, int uid_a)
        {
            var nev = new MySqlParameter("fornev", nev_a);
            var shortname = new MySqlParameter("forshortnama", nev_a);
            var cim = new MySqlParameter("forcim", cim_a);
            var URL = new MySqlParameter("forURL", url_a);
            var adoszam = new MySqlParameter("foradoszam", adoszam_a);            
            var cusers_uid = new MySqlParameter()
            {
                ParameterName = "@users_uid",
                MySqlDbType = MySqlDbType.Int32,
                Direction = System.Data.ParameterDirection.Input,
                Value = 5,
            };
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                 /*
                    context.Database.ExecuteSqlRaw("CALL CreateForgalmazo(@nev, @cim, @URL, @adoszam, @users_uid)",
                           parameters: new[] { nev, cim, URL, adoszam, cusers_uid });
                 */
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis\nNem tudta az új Forgalmazot hozzáadni\nMár van hasonló nevü.");
                return false;
            }
        }
        //-------------------------------------------------------
        public bool UpdateForgalmazo(string nev_a, string shortname_a, string cim_a, string url_a, string adoszam_a)
        {
            var nev = new MySqlParameter("fornev", nev_a);
            var shortname = new MySqlParameter("forshortnama", nev_a);
            var cim = new MySqlParameter("forcim", cim_a);
            var URL = new MySqlParameter("forURL", url_a);
            var adoszam = new MySqlParameter("foradoszam", adoszam_a);;
            var cusers_uid = new MySqlParameter()
            {
                ParameterName = "@users_uid",
                MySqlDbType = MySqlDbType.Int32,
                Direction = System.Data.ParameterDirection.Input,
                Value = 5,
            };
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
               /*     context.Database.ExecuteSqlRaw("CALL UpdateForgalmazo(@nev, @cim, @URL, @adoszam)",
                           parameters: new[] {nev, cim, URL, adoszam });
               */
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis\nNem tudta az Forgalmazot updatelni.");
                return false;
            }
        }

        //-------------------------------------------------------
        public bool DeleteForgalmazo(string? Neve_a)
        {
            //var nev = new MySqlParameter("nev", nev_a);
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    if (ForgalmazosingleOrDefaultRecordExists(Neve_a))
                    {
                        var value = context.cforgalmazo
                            .Include(f => f.cuser)
                            .AsNoTracking()
                            .SingleOrDefault(f => f.fornev == Neve_a);
                        if (value != null)
                        {
                            context.Remove(value);
                            context.SaveChanges();
                        }
                        else
                        {
                            throw new Exception();
                        }
                        return true;
                    }     
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + $"\nAdatbázis HIBA\nNem tudta a Forgalmazot törölni nev: {Neve_a}");
                return false;
            }
        }

        //-------------------------------------------------------
        public List<cForgalmazo> GetForgalmazoAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var forgalmazoList = context.cforgalmazo
                                    .AsNoTracking()
                                    .Include(f => f.cuser).ToList();
                    return forgalmazoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Forgalmazokat listázni 1.");
                return new List<cForgalmazo>();
            }
        }

        //-------------------------------------------------------
        public List<cForgalmazo> GetForgalmazoOrderList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var _forgalmazoList = context.cforgalmazo
                                    .OrderBy(f => f.fornev)
                                    .AsNoTracking().ToList();
                    return _forgalmazoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a forgalmazókat sorbarendezve listázni.");
                return new List<cForgalmazo>();
            }
        }

        //-------------------------------------------------------
        public List<cForgalmazo> GetForgalmazoList(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var forgalmazo = context.cforgalmazo
                                    .Where(f => f.fornev == Neve_a)
                                    .AsNoTracking().ToList();
                                    //.Include(f => f.cuser).ToList();
                    return forgalmazo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a forgalmazókat listázni 2.");
                return new List<cForgalmazo>();
            }
        }
        //-------------------------------------------------------
     /*   public List<cForgalmazo> GetForgalmazoList(int id_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var forgalmazo = context.cforgalmazo
                                    .Where(f => f.id == id_a)
                                    .AsNoTracking().ToList();                   
                    return forgalmazo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a forgalmazókat listázni 2.");
                return new List<cForgalmazo>();
            }
        }*/
        //-------------------------------------------------------
        public cForgalmazo GetForgalmazoSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var forgalmazoList = context.cforgalmazo
                            .AsNoTracking()
                            .SingleOrDefault(f => f.fornev == Neve_a);
                    return forgalmazoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Forgalmazot.");
                return new cForgalmazo();
            }
        }
        //-------------------------------------------------------
        public cForgalmazo GetForgalmazoSingle(int id_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var forgalmazo = context.cforgalmazo
                            .AsNoTracking()
                            .SingleOrDefault(f => f.id == id_a);
                    return forgalmazo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Forgalmazot.");
                return new cForgalmazo();
            }
        }
        //-------------------------------------------------------
        public bool ForgalmazosingleOrDefaultRecordExists(string? Neve_a)
        {
            using (var context = new CibusContext(cOptions.MySQLConnectionString!))
            {
                try
                {
                    var track = context.cforgalmazo
                        .Where(f => f.fornev == Neve_a).SingleOrDefault();
                    if (track != null)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Track not found but exception thrown " + ex.Message);
                    return false;
                }
            }
        }

        //-------------------------------------------------------
        public void PrintForgalmazoData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var forgalmazok = context.cforgalmazo
                  .Include(f => f.cuser);

                foreach (var forgalmazo in forgalmazok)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"neve: {forgalmazo.fornev}");
                    data.AppendLine($"tovid neve: {forgalmazo.forshortname}");
                    data.AppendLine($"forgalmazo.cime: {forgalmazo.forcim}");
                    data.AppendLine($"forgalmazo.URL: {forgalmazo.forURL}");
                    data.AppendLine($"forgalmazo.adoszam: {forgalmazo.foradoszam}");
                    data.AppendLine($"cusers.uname {forgalmazo.cuser!.uname}");
                    Console.WriteLine(data.ToString());
                }
            }
        }
    }
}
