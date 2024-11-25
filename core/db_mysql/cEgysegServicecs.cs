using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public class cEgysegServices : cEgysegInterface
    {
        //-------------------------------------------------------
        public List<cEgyseg> GetEgysegAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var egysegList = context.cegysegek
                                    .Include(e => e.cuser).ToList();                                   
                    /* var egysegList = (from e in context.cegysegek
                                       .Include(e => e.cuser)
                                       select e).ToList();
                    */
                    return egysegList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Egysegek listázni.");
                return new List<cEgyseg>();
            }
        }

        //-------------------------------------------------------
        public List<cEgyseg> GetEgysegList(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var egysegList = context.cegysegek.Include(e => e.cuser)
                            .Where(e => e.egyneve == Neve_a)
                            .ToList();
                /*    var egyseg = context.cegysegek.Include(e => e.cuser)
                            .Single(e => e.Neve == Neve_a);
                    Console.WriteLine($"1> {egyseg.Neve!},{egyseg.Leiras},{egyseg.cuser!.uname} ");*/
                    return egysegList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Egysegek egy name-re (nem talalja) listázni.");
                return new List<cEgyseg>();
            }
        }
        //-------------------------------------------------------
        public List<cEgyseg> GetEgysegOrderList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var gyartoList = context.cegysegek
                                    .OrderBy(e => e.egyneve)
                                    .AsNoTracking().ToList();
                    return gyartoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja az egységeket sorbarendezve listázni.");
                return new List<cEgyseg>();
            }
        }

        //-------------------------------------------------------
        public cEgyseg GetEgysegSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {                   
                    var egyseg = context.cegysegek
                            .AsNoTracking()
                            .SingleOrDefault(e => e.egyneve == Neve_a);                    
                    return egyseg;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Egysegek egy name-re (nem talalja).");
                return new cEgyseg();
            }
        }
        //-------------------------------------------------------
        public cEgyseg GetEgysegSingle(int id_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var egyseg = context.cegysegek
                            .AsNoTracking()
                            .SingleOrDefault(e => e.id == id_a);
                    return egyseg;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Egysegek egy name-re (nem talalja).");
                return new cEgyseg();
            }
        }

        //-------------------------------------------------------
        public void PrintEgysegData(string conn_info_a)
        {            
            using (var context = new CibusContext(conn_info_a!))
            {
                var egysegek = context.cegysegek
                  .Include(e => e.cuser);

                foreach (var egyseg in egysegek)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"egyseg.neve: {egyseg.egyneve}");
                    data.AppendLine($"egyseg.leiras: {egyseg.leiras}");
                    data.AppendLine($"cusers:uname {egyseg.cuser!.uname}");
                    Console.WriteLine(data.ToString());
                }
            }
        }
    }
}
