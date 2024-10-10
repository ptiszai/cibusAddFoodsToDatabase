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
