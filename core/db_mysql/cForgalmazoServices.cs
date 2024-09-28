using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public class cForgalmazoServices : cForgalmazoInterface
    {
        //-------------------------------------------------------
        public List<cForgalmazo> GetForgalmazoAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var forgalmazoList = context.cforgalmazo
                                    .Include(f => f.cuser).ToList();
                    return forgalmazoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Forgalmazokat listázni.");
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
                                    .Where(f => f.nev == Neve_a)
                                    .Include(f => f.cuser).ToList();
                    return forgalmazo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a cForgalmazok listázni.");
                return new List<cForgalmazo>();

            }
        }
        //-------------------------------------------------------
        public cForgalmazo GetForgalmazoSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var forgalmazoList = context.cforgalmazo.Include(f => f.cuser)
                            .Single(f => f.nev == Neve_a);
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
        public void PrintForgalmazoData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var forgalmazok = context.cforgalmazo
                  .Include(f => f.cuser);

                foreach (var forgalmazo in forgalmazok)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"neve: {forgalmazo.nev}");
                    data.AppendLine($"forgalmazo.cime: {forgalmazo.cim}");
                    data.AppendLine($"forgalmazo.URL: {forgalmazo.URL}");
                    data.AppendLine($"forgalmazo.adoszam: {forgalmazo.adoszam}");
                    data.AppendLine($"cusers.uname {forgalmazo.cuser!.uname}");
                    Console.WriteLine(data.ToString());
                }
            }
        }
    }
}
