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
                    data.AppendLine($"Image_large: {kep.Image_large}");
                    data.AppendLine($"Image_small: {kep.Image_small}");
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

       //-------------------------------------------------------
        public bool DeleteKepek(ref cTermek termek_a, cKepek kepek_a)
        {
            if ((kepek_a != null) && (termek_a != null))
            {
                try
                {
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {              
                        context.Remove(kepek_a);
                        termek_a.cIsImage = 0;
                        context.Update(termek_a);
                        context.SaveChanges();              
                        return true;
                    }                
                }
                catch (Exception ex)
                {
                   // MessageBox.Show(ex.Message + $"\nAdatbázis HIBA\nNem tudta a képet törölni.");
                    if (ex.InnerException != null)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudta a képet törölni.");
                    }
                    else
                    {
                        MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudta a képet törölni.");
                    }
                   
                    return false;
                }
            }
            return false;
        }
    }
}
