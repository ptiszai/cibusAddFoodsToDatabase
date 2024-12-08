using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public class cAllergiaServices : cAllergiaInterface
    {
        //-------------------------------------------------------
        public List<cAllergia> GetAllergiaAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var allergiList = context.callergiak.ToList();                                                      
                    return allergiList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Allergiak listázni.");
                return new List<cAllergia>();
            }
        }

        //-------------------------------------------------------
        public List<cAllergia> GetAllergiaList(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var egysegList = context.callergiak
                            .Where(a => a.allergianev == Neve_a)
                            .ToList();                
                    return egysegList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Allergiak egy name-re (nem talalja) listázni.");
                return new List<cAllergia>();
            }
        }
        //-------------------------------------------------------
        public List<cAllergia> GetAllergiaOrderList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var _allergiaList = context.callergiak
                                    .OrderBy(a => a.allergianev)
                                    .AsNoTracking().ToList();
                    return _allergiaList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja az allergiakat sorbarendezve listázni.");
                return new List<cAllergia>();
            }
        }

        //-------------------------------------------------------
        public cAllergia GetAllergiaSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {                   
                    var _allergia = context.callergiak
                            .AsNoTracking()
                            .SingleOrDefault(a => a.allergianev == Neve_a);                    
                    return _allergia;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Allergiak egy name-re (nem talalja).");
                return new cAllergia();
            }
        }
        //-------------------------------------------------------
        public cAllergia GetAllergiaSingle(int id_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var _allergia = context.callergiak
                            .AsNoTracking()
                            .SingleOrDefault(e => e.id == id_a);
                    return _allergia;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Allergia egy name-re (nem talalja).");
                return new cAllergia();
            }
        }        
    }
}
