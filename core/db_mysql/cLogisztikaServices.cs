using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public class cLogisztikaServices : cLogisztikaInterface
    {
        //-------------------------------------------------------
      /*  public List<cLogisztika> GetLogisztikaAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var logisztikaList = context.clogisztika
                                    .Include(l => l.cusers)                                    
                                    .AsNoTracking()
                                    .ToList();
                    return logisztikaList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Logisztikat listázni.");
                return new List<cLogisztika>();
            }
        }*/
    }
}
