using cibusAddFoodsToDatabase.core.db_mysql.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public interface cTermekInterface
    {
        bool GetTermekCount(out int sumTotal_a);
        //bool CreateTermek(string nev_a, string cim_a, string url_a, string adoszam_a, int uid_a);
        //bool DeleteTermek(string nev_a);
        //bool UpdateTermek(string nev_a, string cim_a, string url_a, string adoszam_a);
        List<cTermek> GetTermekList(string Neve_a);
        public List<cTermek> GetTermekOrderList();
        public List<cTermek> GetTermekOrderKategoriaList();
        public List<cTermek> GetTermekOrderForgalmazoList();
        public List<cTermek> GetTermekOrderGyartoList();
        cTermek GetTermekSingle(string? Neve_a);
        bool TermeksingleOrDefaultRecordExists(string? Neve_a);
        void PrintTermekData(string conn_info_a);
    }
}
