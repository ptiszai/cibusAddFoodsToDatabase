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
    public class cOsszetevokListaServices
    {

        //-------------------------------------------------------
        public cOsszetevokLista? GetOsszetevokListaSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var osszetevokLista = context.cosszetevokLista
                            .AsNoTracking()
                            .SingleOrDefault(e => e.Nev == Neve_a);
                    return osszetevokLista;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Kategoriat egy name-re (nem talalja) listázni.");
                return new cOsszetevokLista();
            }
        }
        public void PrintOsszetevokListaData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var osszetevokLista = context.cosszetevokLista
                     //.Include(o => o.cTermek)
                     .AsNoTracking()
                  .ToList();
                if (osszetevokLista == null)
                {
                    Console.WriteLine($"OsszetevokLista üres.");
                    return;
                }

                foreach (var osszetevok in osszetevokLista)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"neve: {osszetevok.Nev}");
                    data.AppendLine($"osszetevok.Mennyiseg_egyseg: {osszetevok.Mennyiseg_egyseg}");
                    data.AppendLine($"osszetevok.Osszetevokbazis: {osszetevok.Osszetevokbazis}");
                   // data.AppendLine($"osszetevok.Idtermek: {osszetevok.}");                                       
                    Console.WriteLine(data.ToString());
                    if (osszetevok.cTermek != null)
                    {
                        Console.WriteLine($"osszetevok.cTermek.Neve: {osszetevok.cTermek.Count}");
                    }
                    else 
                    {
                        Console.WriteLine($"osszetevok.cTermek üres.");
                    }
                }
            }
        }
    }
}
