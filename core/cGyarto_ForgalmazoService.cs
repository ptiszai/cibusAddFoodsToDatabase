using cibusAddFoodsToDatabase.core.db_mysql;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core
{
    public class cGyarto_ForgalmazoService : cGyarto_ForgalmazoInterface
    {
        //-------------------------------------------------------
        public List<cGyarto_Forgalmazo> GetGyarto_ForgalmazoAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var gyarto_forgalmazoList = context.cgyarto_forgalmazo
                                    .Include(e => e.cuser).ToList();
                    return gyarto_forgalmazoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Gyartok/Forgalmazok listázni.");
                return new List<cGyarto_Forgalmazo>();
            }
        }
        //-------------------------------------------------------
        public List<cGyarto_Forgalmazo> GetGyarto_ForgalmazoList(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var gyarto_forgalmazoList = context.cgyarto_forgalmazo
                                    .Where(e => e.Gyartonev == Neve_a)  
                                    .Include(e => e.cuser).ToList();                    
                    return gyarto_forgalmazoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Gyartok/Forgalmazok listázni.");
                return new List<cGyarto_Forgalmazo>();
            }
        }
        //-------------------------------------------------------
        public List<cGyarto_Forgalmazo> GetonlyForgalmazoList(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var gyarto_forgalmazoList = context.cgyarto_forgalmazo
                                    .Where(e => e.Forgalmazonev == Neve_a)
                                    .Include(e => e.cuser).ToList();
                    return gyarto_forgalmazoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Forgalmazok listázni.");
                return new List<cGyarto_Forgalmazo>();
            }
        }
        //-------------------------------------------------------
        public cGyarto_Forgalmazo GetGyarto_ForgalmazoSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {                    
                    var gyarto_forgalmazoList = context.cgyarto_forgalmazo.Include(gy => gy.cuser)
                            .Single(gy => gy.Gyartonev == Neve_a);
                    return gyarto_forgalmazoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Gyarto.");
                return new cGyarto_Forgalmazo();
            }
        }
        //-------------------------------------------------------
        public cGyarto_Forgalmazo GetonlyForgalmazoSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var gyarto_forgalmazoList = context.cgyarto_forgalmazo.Include(gy => gy.cuser)
                            .Single(gy => gy.Forgalmazonev == Neve_a);
                    return gyarto_forgalmazoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Forgalmazo.");
                return new cGyarto_Forgalmazo();
            }
        }

        //-------------------------------------------------------
        public void PrintGyarto_ForgalmazoData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var gyartok_forgalmazok = context.cgyarto_forgalmazo
                  .Include(e => e.cuser);

                foreach (var gyarto_forgalmazo in gyartok_forgalmazok)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"gyarto.neve: {gyarto_forgalmazo.Gyartonev}");
                    data.AppendLine($"gyarto.cime: {gyarto_forgalmazo.Gyartocim}");
                    data.AppendLine($"gyarto.URL: {gyarto_forgalmazo.GyartoURL}");
                    data.AppendLine($"gyarto.adoszam: {gyarto_forgalmazo.Gyartoadoszam}");
                    data.AppendLine($"forgalmazo.neve: {gyarto_forgalmazo.Forgalmazonev}");
                    data.AppendLine($"forgalmazo.URL: {gyarto_forgalmazo.ForgalmazoURL}");
                    data.AppendLine($"gyarto.engedelyszam: {gyarto_forgalmazo.Engedelyszam}");
                    data.AppendLine($"gyarto.FELIR: {gyarto_forgalmazo.FELIR}");
                    data.AppendLine($"cusers.uname {gyarto_forgalmazo.cuser!.uname}");
                    Console.WriteLine(data.ToString());
                }
            }
        }
    }
}
