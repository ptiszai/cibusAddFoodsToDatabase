using cibusAddFoodsToDatabase.core.db_mysql.models;
using System;

namespace cibusAddFoodsToDatabase.core
{
    public interface cKategoriaInterface
    {                    
        List<cKategoria> GetKategoriaAllList();
        List<cKategoria> GetKategoriaList(string Neve_a);
        List<cKategoria> GetKategoriaOrderList();
        cKategoria GetKategoriaSingle(string? Neve_a);
        void PrintKategoriaData(string conn_info_a);
    }
}
