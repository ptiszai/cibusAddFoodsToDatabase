using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core
{
    public class cGyartoServices : cGyartoInterface
    {
        //-------------------------------------------------------
        public bool CountGyarto(out int sumTotal_a, out int countRow_a)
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
                  /*  int tt = context.Database.ExecuteSqlRaw("CALL CountGyarto(@SumTotal, @CountRow)",
                           parameters: param);
                    sumTotal_a = Convert.ToInt32(param[0].Value);
                    countRow_a = Convert.ToInt32(param[1].Value);
                  */
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Gyarto számát.");
                return false;
            }
        }
        //-------------------------------------------------------
          public bool CreateGyarto(string nev_a, string cim_a, string url_a, string adoszam_a, string engedelyszam_a, string felir_a, int uid_a)
          {
              var nev = new MySqlParameter("nev", nev_a);
              var cim = new MySqlParameter("cim", cim_a);
              var URL = new MySqlParameter("URL", url_a);
              var adoszam = new MySqlParameter("adoszam", adoszam_a);
              var engedelyszam = new MySqlParameter("engedelyszam", engedelyszam_a);
              var FELIR = new MySqlParameter("FELIR", felir_a);             
              var cusers_uid = new MySqlParameter()
                {
                    ParameterName = "@users_uid",
                    MySqlDbType = MySqlDbType.Int32,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = 4,
                };
            try
              {
                  using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                  {
              /*        context.Database.ExecuteSqlRaw("CALL CreateGyarto(@nev, @cim, @URL, @adoszam, @engedelyszam, @FELIR, @users_uid)", 
                             parameters: new[] { nev, cim, URL, adoszam, engedelyszam, FELIR, cusers_uid });
              */
                  }
                  return true;
              }
              catch (Exception ex)
              {
                  MessageBox.Show(ex.Message + "\nAdatbázis\nNem tudta az új Gyartot hozzáadni\nMár van hasonló nevü.");
                  return false;
              }
          }
        //-------------------------------------------------------
        public bool UpdateGyarto(string nev_a, string cim_a, string url_a, string adoszam_a, string engedelyszam_a, string felir_a, int uid_a)
        {
            var nev = new MySqlParameter("nev", nev_a);
            var cim = new MySqlParameter("cim", cim_a);
            var URL = new MySqlParameter("URL", url_a);
            var adoszam = new MySqlParameter("adoszam", adoszam_a);
            var engedelyszam = new MySqlParameter("engedelyszam", engedelyszam_a);
            var FELIR = new MySqlParameter("FELIR", felir_a);
            var cusers_uid = new MySqlParameter()
            {
                ParameterName = "@users_uid",
                MySqlDbType = MySqlDbType.Int32,
                Direction = System.Data.ParameterDirection.Input,
                Value = 4,
            };
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                /*    context.Database.ExecuteSqlRaw("CALL UpdateGyarto(@nev, @cim, @URL, @adoszam, @engedelyszam, @FELIR, @users_uid)",
                           parameters: new[] { nev, cim, URL, adoszam, engedelyszam, FELIR, cusers_uid });
                */
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis\nNem tudta az Gyartot updatelni.");
                return false;
            }
        }
        //-------------------------------------------------------
    /*    public bool DeleteGyarto(string nev_a)
        {
            var nev = new MySqlParameter("nev", nev_a);            
             try
             {
                 using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                 {
                     context.Database.ExecuteSqlRaw("CALL DeleteGyarto(@nev)",
                       parameters: new[] { nev });
                  
                 }
                 return true;
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.Message + $"\nAdatbázis HIBA\nNem tudta a Gyartot törölni nev: {nev_a}");
                 return false;
             }
        }*/

        //-------------------------------------------------------
        public List<cGyarto> GetGyartoAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var gyartoList = context.cgyarto
                                    .AsNoTracking().ToList();
                                    //.Include(e => e.cuser).ToList();
                    return gyartoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Gyartok listázni.");
                return new List<cGyarto>();
            }
        }
        //-------------------------------------------------------
        public List<cGyarto> GetGyartoList(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var gyarto = context.cgyarto
                                    .Where(gy => gy.gyarnev == Neve_a)
                                    .AsNoTracking().ToList();
                    // .Include(gy => gy.cuser).ToList();                    
                    return gyarto;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a gyartókat listázni.");
                return new List<cGyarto>();
            }
        }

        //-------------------------------------------------------
        public List<cGyarto> GetGyartoOrderList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var gyartoList = context.cgyarto
                                    .OrderBy(gy => gy.gyarnev)
                                    .AsNoTracking().ToList();                    
                    return gyartoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a gyártókat sorbarendezve listázni.");
                return new List<cGyarto>();
            }
        }

        //-------------------------------------------------------
        public cGyarto GetGyartoSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {                    
                    var _gyarto = context.cgyarto
                            .Include(gy => gy.cuser)
                            .AsNoTracking()
                            .SingleOrDefault(gy => gy.gyarnev == Neve_a);
                    return _gyarto;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Gyarto.");
                return new cGyarto();
            }
        }
        public cGyarto GetGyartoSingle(int id_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var _gyarto = context.cgyarto                            
                            .AsNoTracking()
                            .SingleOrDefault(gy => gy.id == id_a);
                    return _gyarto;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Gyarto.");
                return new cGyarto();
            }
        }
        //-------------------------------------------------------
        public bool GyartosingleOrDefaultRecordExists(string? Neve_a)
        {
            using (var context = new CibusContext(cOptions.MySQLConnectionString!))
            {
                try
                {
                    var track = context.cgyarto
                        .AsNoTracking()
                        .Where(f => f.gyarnev == Neve_a).SingleOrDefault();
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
        public bool DeleteGyarto(string? Neve_a)
        {           
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    if (GyartosingleOrDefaultRecordExists(Neve_a))
                    {
                        var value = context.cgyarto
                            .Include(f => f.cuser)
                            .AsNoTracking()
                            .SingleOrDefault(f => f.gyarnev == Neve_a);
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
                MessageBox.Show(ex.Message + $"\nAdatbázis HIBA\nNem tudta a Gyártót törölni nev: {Neve_a}");
                return false;
            }
        }

        //-------------------------------------------------------
        public void PrintGyartoData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var gyartok = context.cgyarto
                  .Include(e => e.cuser);

                foreach (var gyarto in gyartok)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"neve: {gyarto.gyarnev}");
                    data.AppendLine($"gyarto.cime: {gyarto.gyarcim}");
                    data.AppendLine($"gyarto.URL: {gyarto.gyarURL}");
                    data.AppendLine($"gyarto.adoszam: {gyarto.gyaradoszam}");                    
                    data.AppendLine($"gyarto.engedelyszam: {gyarto.gyarEngedelyszam}");
                    data.AppendLine($"gyarto.FELIR: {gyarto.gyarFELIR}");
                    data.AppendLine($"cusers.uname {gyarto.cuser!.uname}");
                    Console.WriteLine(data.ToString());
                }
            }
        }
    }
}
