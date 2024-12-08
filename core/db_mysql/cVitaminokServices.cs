using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public class cVitaminokServices : cVitaminokInterface
    {
        //-------------------------------------------------------
        public cVitaminasvany? GetVitaminokSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var vitaminok = context.cvitaminasvany
                            .AsNoTracking()
                            .SingleOrDefault(v => v.vitNev == Neve_a);
                    return vitaminok;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Vitaminok-at egy name-re (nem talalja) listázni.");
                return new cVitaminasvany();
            }
        }

        //-------------------------------------------------------
        public cVitaminasvany? GetVitaminokSingleFromTermekId(int? termekid_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var vitaminok = context.cvitaminasvany
                            .AsNoTracking()
                            .SingleOrDefault(v => v.ctermekid == termekid_a);
                    return vitaminok;
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException!.Message + "\nAdatbázis HIBA\nNem tudja a Vitaminok-at termek id-re listázni.");
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n" + "\nAdatbázis HIBA\nNem tudja a Vitaminok-at termek id-re listázni.");
                }
                //MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Vitaminok-at termek id-re listázni.");
                return new cVitaminasvany();
            }
        }

        //-------------------------------------------------------
        public List<cVitaminasvany> GetVitaminokAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var _vitaminokLista = context.cvitaminasvany
                               //     .Include(o => o.cTermek)
                                    .AsNoTracking()
                                    .ToList();
                    return _vitaminokLista;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Vitaminokat listázni.");
                return new List<cVitaminasvany>();
            }
        }
    }
}
