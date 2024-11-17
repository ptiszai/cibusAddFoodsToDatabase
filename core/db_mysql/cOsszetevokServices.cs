using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    //-------------------------------------------------------
    public class cOsszetevokServices : cOsszetevokInterface
    {
        public void PrintOsszetevokData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var osszetevokLista = context.cosszetevok
                     //.Include(o => o.cTermek)
                     .AsNoTracking()
                  .ToList();
                if (osszetevokLista == null)
                {
                    Console.WriteLine($"Osszetevok üres.");
                    return;
                }

                foreach (var osszetevok in osszetevokLista)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"neve: {osszetevok.osszNev}");
                    data.AppendLine($"osszetevok.Mennyiseg_egyseg: {osszetevok.Mennyiseg_egyseg1}");
                    data.AppendLine($"osszetevok.Osszetevokbazis: {osszetevok.Osszetevokbazis}");
                   // data.AppendLine($"osszetevok.Idtermek: {osszetevok.}");                                       
                    Console.WriteLine(data.ToString());
                    if (osszetevok.cTermek != null)
                    {
                        Console.WriteLine($"osszetevok.cTermek.Neve: {osszetevok.cTermek.Neve}");
                    }
                    else 
                    {
                        Console.WriteLine($"osszetevok.cTermek üres.");
                    }
                }
            }
        }
        //-------------------------------------------------------
        public cOsszetevok? GetOsszetevokSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var osszetevokLista = context.cosszetevok
                            .AsNoTracking()
                            .SingleOrDefault(e => e.osszNev == Neve_a);
                    return osszetevokLista;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Összetevők egy name-re (nem talalja) listázni.");
                return new cOsszetevok();
            }
        }

        //-------------------------------------------------------
        public List<cOsszetevok> GetOsszetevokAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var _osszetevok = context.cosszetevok
                                    .Include(o => o.cTermek)
                                    .AsNoTracking()
                                    .ToList();
                    return _osszetevok;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Összetevők listázni.");
                return new List<cOsszetevok>();
            }
        }
    }
}
