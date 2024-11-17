using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public class cKepekServices : cKepekInterface
    {
        public void PrintKepekData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var kepekLista = context.ckepek
                     //.Include(o => o.cTermek)
                     .AsNoTracking()
                  .ToList();
                if (kepekLista == null)
                {
                    Console.WriteLine($"Kepek üres.");
                    return;
                }

                foreach (var kep in kepekLista)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"neve: {kep.kepNev}");
                   // data.AppendLine($"termek.Neve: {kep.cTermek!.Neve}");
                    data.AppendLine($"kep.Format: {kep.Format}");
                    // data.AppendLine($"osszetevok.Idtermek: {osszetevok.}");                                       
                    //Console.WriteLine(data.ToString());
                    if (kep.cTermek != null)
                    {
                        data.AppendLine($"termek.Neve: {kep.cTermek!.Neve}");
                       // Console.WriteLine($"kepek.cTermek.Neve: {kep.cTermek.Neve}");
                    }
                    else
                    {
                        data.AppendLine($"termek.Neve: üres");
                        //Console.WriteLine($"kepek.cTermek üres.");
                    }
                    Console.WriteLine(data.ToString());
                }
            }
        }



        //-------------------------------------------------------
        public cKepek? GetKepekSingle(int? id_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var kep = context.ckepek
                            .AsNoTracking()
                         //   .Include(k => k.cTermek)
                            .SingleOrDefault(k => k.ctermekid == id_a);
                    return kep;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem talalja a kepet termek name-re.");
                return new cKepek();
            }
        }

        //-------------------------------------------------------
        public List<cKepek> GetKepekAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var _kepek = context.ckepek
                                    .Include(o => o.cTermek)
                                    .AsNoTracking()
                                    .ToList();
                    return _kepek;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Kepek listázni.");
                return new List<cKepek>();
            }
        }
    }
}
