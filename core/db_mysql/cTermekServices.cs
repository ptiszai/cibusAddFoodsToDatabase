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
    public class cTermekServices : cTermekInterface
    {
        //-------------------------------------------------------
        public bool CountTermek(out int sumTotal_a)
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
                  /*  int tt = context.Database.ExecuteSqlRaw("CALL CountTermek(@SumTotal)",
                           parameters: param);
                  */
                    sumTotal_a = Convert.ToInt32(param[0].Value);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Termek számát.");
                return false;
            }
        }
       
        //-------------------------------------------------------
        public List<cTermek> GetTermekAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    //context.ctermek.Debug
                    var termekList = context.ctermek                                    
                                    .Include(t => t.cuser)
                                    .Include(t => t.cgyarto)
                                    .Include(t => t.cforgalmazo)
                                    .Include(t => t.ckategoria)
                                    .Include(t => t.cegysegek)
                                    .Include(t => t.cosszetevokLista)
                                    .AsNoTracking()
                                    .ToList();
                    return termekList;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"ERROR: GetTermekAllList \n: {ex.StackTrace}");
               // Console.WriteLine($"ERROR: GetTermekAllList \n: {ex.InnerException.Message}");
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Termekeket listázni 1.");
                return new List<cTermek>();
            }
        }
        //-------------------------------------------------------
        public List<cTermek> GetTermekList(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var termek = context.ctermek
                                    .Where(t => t.Neve == Neve_a)
                                    .Include(t => t.ckategoria)
                                    .Include(t => t.cuser)
                                    .AsNoTracking()
                                    .ToList();
                    return termek;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a cTermekek listázni 2.");
                return new List<cTermek>();
            }
        }

        //-------------------------------------------------------
        public cTermek GetTermekSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var termek = context.ctermek
                       // .Include(t => t.ckategoria)
                       // .Include(t => t.cuser)
                        .AsNoTracking()
                        .SingleOrDefault(t => t.Neve == Neve_a);
                    return termek;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Termeket 3.");
                return new cTermek();
            }
        }

        //-------------------------------------------------------
        public bool TermeksingleOrDefaultRecordExists(string? Neve_a)
        {
            using (var context = new CibusContext(cOptions.MySQLConnectionString!))
            {
                try
                {
                    var track = context.ctermek
                        .AsNoTracking()
                        .Where(t => t.Neve == Neve_a).SingleOrDefault();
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
        public bool ForgalmazoSingleOrDefaultRecordExists(string? fNeve_a)
        {
            using (var context = new CibusContext(cOptions.MySQLConnectionString!))
            {
                try
                {
                    //bool track = true;
                    var track = context.ctermek
                        .Include(f => f.cforgalmazo)
                        .AsNoTracking()
                        .Where(f => f.cforgalmazo!.nev == fNeve_a).SingleOrDefault();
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
                    MessageBox.Show("ForgalmazoSingleOrDefaultRecordExists:" + ex.Message+"\n"+ex.StackTrace, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                   // Console.WriteLine("Track not found but exception thrown " + ex.Message);
                    return false;
                }
            }
        }
        //-------------------------------------------------------
        public bool GyartoSingleOrDefaultRecordExists(string? gyNeve_a)
        {
            using (var context = new CibusContext(cOptions.MySQLConnectionString!))
            {
                try
                {
                   // bool track = true;
                    var track = context.ctermek
                        .Include(f => f.cgyarto)
                        .AsNoTracking()
                        .Where(f => f.cgyarto!.nev == gyNeve_a).SingleOrDefault();
                    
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
                    MessageBox.Show("GyartoSingleOrDefaultRecordExists:" + ex.Message + "\n" + ex.StackTrace, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    // Console.WriteLine("Track not found but exception thrown " + ex.Message);
                    return false;
                }
            }
        }
        //-------------------------------------------------------
        public void PrintTermekData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var termekek = context.ctermek
                  .Include(t => t.ckategoria)
                  .Include(t => t.cegysegek)
                  .Include(t => t.cuser)
                  .Include(t => t.cforgalmazo)
                 // .AsNoTracking()
                  .ToList();
                  ;

                foreach (var termek in termekek)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"neve: {termek.Neve}");
                    data.AppendLine($"termek.neveShort: {termek.NeveShort}");
                    data.AppendLine($"termek.JogszabalyNeve: {termek.JogszabalyiNeve}");
                  //  data.AppendLine($"cegyseg.neve {termek.cgyarto!.nev}");
                    data.AppendLine($"cusers.uname {termek.cuser!.uname}");                    
                  //  data.AppendLine($"ckategoria.neve {termek.ckategoria!.neve}");
               //     data.AppendLine($"cegyseg.neve {termek.cegysegek!.neve}");
                  //  data.AppendLine($"cforgalom.neve {termek.cforgalmazo!.nev}");
                    Console.WriteLine(data.ToString());
                }
            }
        }
    }
}
