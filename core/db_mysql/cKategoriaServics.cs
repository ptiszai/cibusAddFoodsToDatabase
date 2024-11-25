using System.Text;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using cibusAddFoodsToDatabase.core.db_mysql;
using Microsoft.EntityFrameworkCore;

namespace cibusAddFoodsToDatabase.core
{
    public class cKategoriaServices : cKategoriaInterface
    {
        //-------------------------------------------------------
        public List<cKategoria> GetKategoriaAllList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var kategoriakList = context.ckategoria.ToList();
                                   // .Include(e => e.cuser).ToList();
                    return kategoriakList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Kategoriakat listázni.");
                return new List<cKategoria>();
            }
        }
        //-------------------------------------------------------
        public List<cKategoria> GetKategoriaList(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var kategoriakList = context.ckategoria
                            .Where(k => k.katneve == Neve_a)
                            .ToList();             
                    return kategoriakList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Kategoriat egy name-re (nem talalja) listázni.");
                return new List<cKategoria>();
            }
        }

        //-------------------------------------------------------
        public List<cKategoria> GetKategoriaOrderList()
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var gyartoList = context.ckategoria
                                    .OrderBy(k => k.katneve)
                                    .AsNoTracking().ToList();
                    return gyartoList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a kategoriakat sorbarendezve listázni.");
                return new List<cKategoria>();
            }
        }

        //-------------------------------------------------------
        public cKategoria? GetKategoriaSingle(string? Neve_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var kategoria = context.ckategoria
                            .AsNoTracking()
                            .SingleOrDefault(e => e.katneve == Neve_a);
                    return kategoria;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Kategoriat egy name-re (nem talalja) listázni.");
                return new cKategoria();
            }
        }
        //-------------------------------------------------------
        public cKategoria? GetKategoriaSingle(int id_a)
        {
            try
            {
                using (var context = new CibusContext(cOptions.MySQLConnectionString!))
                {
                    var kategoria = context.ckategoria
                            .AsNoTracking()
                            .SingleOrDefault(e => e.id == id_a);
                    return kategoria;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nAdatbázis HIBA\nNem tudja a Kategoriat egy name-re (nem talalja) listázni.");
                return new cKategoria();
            }
        }
        //
        //-------------------------------------------------------
        public void PrintKategoriaData(string conn_info_a)
        {
            using (var context = new CibusContext(conn_info_a!))
            {
                var kategoriak = context.cegysegek;
                
                foreach (var kategoria in kategoriak)
                {
                    var data = new StringBuilder();
                    data.AppendLine($"kategoria.neve: {kategoria.egyneve}");                   
                    Console.WriteLine(data.ToString());
                }
            }
        }
    }
}
