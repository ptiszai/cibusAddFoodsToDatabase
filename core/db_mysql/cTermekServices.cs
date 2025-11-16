using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public class cTermekServices : cTermekInterface
    {
        //-------------------------------------------------------
        public bool GetTermekCount(out int sumTotal_a)
        {
            sumTotal_a = 0;
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    int _termekcount = context.ctermek
                                        .Count();
                    sumTotal_a = _termekcount;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a termek számát beolvasni.");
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
                     var   _termekList = context.ctermek                                        
                                  //      .Include(t => t.cuser)
                                        .Include(t => t.cgyarto)
                                        .Include(t => t.cforgalmazo)
                                        .Include(t => t.ckategoria)
                                        .Include(t => t.cegysegek)
                                        .Include(t => t.cosszetevok)                                      
                                        .AsNoTracking()
                                        .ToList();
                    if (_termekList is null)
                    {
                        return null;
                    }
                   // if (Convert.IsDBNul
                  /*  var imageData = item.Photo;

                    using (var ms = new MemoryStream(imageData, 0, imageData.Length))
                    {
                        ms.Write(imageData, 0, imageData.Length);
                        photoContainer.Picture = Image.FromStream(ms, true);
                    }*/

                    return _termekList;
                }
            }
            catch (Exception ex)
            {
              
               // MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Termekeket listázni 1.");
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "Adatbázis HIBA\nNem tudja a táblákat listázni");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a Termekeket listázni 1.");
                }
                return new List<cTermek>();
            }
        }
        //-------------------------------------------------------
        public List<cTermek> GetTermekOrderList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {                 
                      var  termekList = context.ctermek
                                        .OrderBy(e => e.Neve)
                                       // .Include(t => t.cuser)
                                        .Include(t => t.cgyarto)
                                        .Include(t => t.cforgalmazo)
                                        .Include(t => t.ckategoria)
                                        .Include(t => t.cegysegek)
                                        .Include(t => t.cosszetevok)
                                        .AsNoTracking()
                                        .ToList();
                    
                    return termekList;
                }
            }
            catch (Exception ex)
            {                
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Termekeket karakter szerint sorba rendezni listázni 1.");
                return new List<cTermek>();
            }
        }

        //-------------------------------------------------------
        public List<cTermek> GetTermekOrderIdList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var termekList = context.ctermek
                                      .OrderBy(e => e.Id)
                                      // .Include(t => t.cuser)
                                      .Include(t => t.cgyarto)
                                      .Include(t => t.cforgalmazo)
                                      .Include(t => t.ckategoria)
                                      .Include(t => t.cegysegek)
                                      .Include(t => t.cosszetevok)
                                      .AsNoTracking()
                                      .ToList();

                    return termekList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Termekeket karakter szerint sorba rendezni listázni 1.");
                return new List<cTermek>();
            }
        }


        public List<cTermek> GetTermekOrderKategoriaList()
        {// https://stackoverflow.com/questions/54859088/orderby-in-include-child-using-ef-core
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var termekList = context.ctermek
                                      .Include(t => t.ckategoria)
                                      .OrderBy(e => e.ckategoria.katneve)
                                      .Where(k =>k.Neve != "nincs" )
                                      //.OrderBy(k => k.Neve)                                      
                                      //.Include(t => t.cuser)
                                      .Include(t => t.cgyarto)
                                      .Include(t => t.cforgalmazo)
                                      .Include(t => t.cegysegek)
                                      .Include(t => t.cosszetevok)
                                      .AsNoTracking()                    
                                      .ToList();

                    return termekList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Termekeket karakter szerint sorba rendezni listázni 1.");
                return new List<cTermek>();
            }
        }
        public List<cTermek> GetTermekOrderForgalmazoList()
        {// https://stackoverflow.com/questions/54859088/orderby-in-include-child-using-ef-core
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var termekList = context.ctermek
                                      .Include(t => t.ckategoria)                                     
                                      .Where(k => k.Neve != "nincs")                                      
                                      .Include(t => t.cgyarto)
                                      .Include(t => t.cforgalmazo)
                                      .OrderBy(f => f.cforgalmazo.forshortname)
                                      .Include(t => t.cegysegek)
                                      .Include(t => t.cosszetevok)
                                      .AsNoTracking()
                                      .ToList();

                    return termekList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Termekeket karakter szerint sorba rendezni listázni 3.");
                return new List<cTermek>();
            }
        }
        public List<cTermek> GetTermekOrderGyartoList()
        {// https://stackoverflow.com/questions/54859088/orderby-in-include-child-using-ef-core
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var termekList = context.ctermek
                                      .Include(t => t.ckategoria)
                                      .Where(k => k.Neve != "nincs")
                                      .Include(t => t.cgyarto)
                                      .OrderBy(gy => gy.cgyarto.gyarnev)
                                      .Include(t => t.cforgalmazo)                                     
                                      .Include(t => t.cegysegek)
                                      .Include(t => t.cosszetevok)
                                      .AsNoTracking()
                                      .ToList();

                    return termekList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Termekeket karakter szerint sorba rendezni listázni 3.");
                return new List<cTermek>();
            }
        }
        /*  public async Task<Parent> GetParent(int id)
          {
              return await context.Parents
                  .Include(p => p.Children.OrderBy(c => c.Sequence))
                  .SingleOrDefaultAsync(p => p.Id == id);
          }*/
        //-------------------------------------------------------
        public List<cTermek> GetTermekList(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var termek = context.ctermek
                                    .Where(t => t.Neve == Neve_a)
                                    .Include(t => t.cuser)
                                    .Include(t => t.cgyarto)
                                    .Include(t => t.cforgalmazo)
                                    .Include(t => t.ckategoria)
                                    .Include(t => t.cegysegek)
                                    .Include(t => t.cosszetevok)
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
                        .Where(f => f.cforgalmazo!.fornev == fNeve_a).SingleOrDefault();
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
                        .Where(f => f.cgyarto!.gyarnev == gyNeve_a).SingleOrDefault();
                    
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
        public bool DeleteTermek(string? Neve_a)
        {           
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    if (TermeksingleOrDefaultRecordExists(Neve_a))
                    {
                        var value = context.ctermek
                           // .Include(f => f.cuser)
                            .AsNoTracking()
                            .SingleOrDefault(t => t.Neve == Neve_a);
                        if (value != null)
                        {
                            DeleteKep(ref value);
                            DeleteOsszetevok(ref value);                        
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
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + $"\nAdatbázis HIBA\nNem tudta a terméket törölni nev: {Neve_a}");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + $"\nAdatbázis HIBA\nNem tudta a terméket törölni nev: {Neve_a}");
                }
              //  MessageBox.Show(ex.Message + $"\nAdatbázis HIBA\nNem tudta a terméket törölni nev: {Neve_a}");
                return false;
            }
        }

        //-------------------------------------------------------
        public bool DeleteKep(ref cTermek termek_a)
        {
            if (termek_a != null)
            {
            int _tid = termek_a.Id;
                try
                {
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                    var _kep = context.ckepek
                        .AsNoTracking()                        
                        .SingleOrDefault(k => k.ctermekid == _tid);
                        if ( _kep == null)
                        {
                            return false;
                        }
                        context.Remove(_kep);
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
        //-------------------------------------------------------
        public bool DeleteOsszetevok(ref cTermek termek_a)
        {
            if (termek_a != null)
            {
                int _tid = termek_a.Id;
                try
                {
                    using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                    {
                        var _kep = context.cosszetevok
                            .AsNoTracking()
                            .SingleOrDefault(k => k.ctermekid == _tid);
                        if (_kep == null)
                        {
                            return false;
                        }
                        context.Remove(_kep);                        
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
                    data.AppendLine($"termek.mennyiseg: {termek.Mennyiseg}");
                    data.AppendLine($"termek.JogszabalyNeve: {termek.JogszabalyiNev}");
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
